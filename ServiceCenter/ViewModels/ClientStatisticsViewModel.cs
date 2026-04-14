namespace ServiceCenter.ViewModels
{
    public class ClientStatisticsViewModel
    {
        public int TotalClients { get; set; }
        public int NewThisMonth { get; set; }
        public int WithDiscountCard { get; set; }
        public decimal TotalSpent { get; set; }
        public decimal AverageOrderValue { get; set; }
    }
}