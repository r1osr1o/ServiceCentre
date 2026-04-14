namespace ServiceCenter.ViewModels
{
    public class OrderItemStatistics
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int TotalQuantity { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}