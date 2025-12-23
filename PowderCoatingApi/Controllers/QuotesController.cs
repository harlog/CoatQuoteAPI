using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PowderCoatingApi.Data;
using PowderCoatingApi.Models;

namespace PowderCoatingApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuotesController : ControllerBase
    {
        private readonly AppDbContext _context;
        public QuotesController(AppDbContext context)
        {
            _context = context;
        }

        public class QuoteRequest
        {
            public double LengthMm { get; set; }
            public double WidthMm { get; set; }
            public double HeightMm { get; set; }

            public string Material { get; set; }       // MS, SS, GI, Aluminium
            public int Quantity { get; set; }

            public string PowderType { get; set; }     // Epoxy, Polyester, PU, etc.
            public string Finish { get; set; }         // Glossy, Matt, Texture

            public bool IsAllSidesCoated { get; set; } = true;

        }

        [HttpPost]
        public async Task<IActionResult> CalculateQuote([FromBody] QuoteRequest req)
        {
            double l = req.LengthMm / 1000.0;
            double w = req.WidthMm / 1000.0;
            double h = req.HeightMm / 1000.0;

            // Calculate surface area (sq meters) of all 6 sides
            double areaSqM = 2 * (l * w + w * h + h * l);

            // Convert sq-m to sq-ft
            double areaSqFt = areaSqM * 10.7639;

            // If not coating all sides, apply a basic reduction (industry norm)
            if (!req.IsAllSidesCoated)
                areaSqFt *= 0.85;   // Typical 5-side coating factor

            // Get rate based on material + powder + finish
            double ratePerSqFt = GetBaseRate(req.Material, req.PowderType, req.Finish);

            // Final price
            double totalPrice = areaSqFt * ratePerSqFt * req.Quantity;

            var quote = new Quote
            {
                Material = req.Material,
                SurfaceArea = areaSqFt,
                Quantity = req.Quantity,
                Price = totalPrice
            };

            _context.Quotes.Add(quote);
            await _context.SaveChangesAsync();

            return Ok(quote);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllQuotes()
        {
            var quotes = await _context.Quotes
                                       .OrderByDescending(q => q.Id)
                                       .ToListAsync();

            return Ok(quotes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetQuoteById(int id)
        {
            var quote = await _context.Quotes.FindAsync(id);

            if (quote == null)
                return NotFound(new { message = "Quote not found" });

            return Ok(quote);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateQuote(int id, [FromBody] Quote updated)
        {
            var quote = await _context.Quotes.FindAsync(id);
            if (quote == null)
                return NotFound(new { message = "Quote not found" });

            // Update fields the user is allowed to modify
            quote.Material = updated.Material;
            quote.SurfaceArea = updated.SurfaceArea;
            quote.Quantity = updated.Quantity;
            quote.Price = updated.Price;

            await _context.SaveChangesAsync();

            return Ok(quote);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQuote(int id)
        {
            var quote = await _context.Quotes.FindAsync(id);

            if (quote == null)
                return NotFound(new { message = "Quote not found" });

            _context.Quotes.Remove(quote);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Quote deleted successfully" });
        }


        double GetBaseRate(string material, string powder, string finish)
        {
            double rate = 2.5;  // default base rate

            if (material == "Aluminium") rate += 0.5;
            if (powder == "PU") rate += 1.0;
            if (finish == "Texture") rate += 0.8;

            return rate;
        }
    }
}
