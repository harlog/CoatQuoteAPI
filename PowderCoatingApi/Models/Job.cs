namespace PowderCoatingApi.Models
{
    public class Job
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public string Material { get; set; }
        public string Color { get; set; }
        public int Quantity { get; set; }
        public string Status { get; set; } = "Received";
        public DateTime DueDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
