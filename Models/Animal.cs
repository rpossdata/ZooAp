namespace ZooAPI.Models
{
    public class Animal
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public double Mass { get; set; }
        public int Quantity { get; set; } = 1;
        public string Unit { get; set; } = "szt.";
        public string? Notes { get; set; }
    }
}
