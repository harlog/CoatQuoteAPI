namespace PowderCoatingApi.Models
{
    public class Quote
    {
        public int Id { get; set; }
        public string Material { get; set; }
        public double SurfaceArea { get; set; }
        public int Quantity { get; set; }
        public double Price { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
