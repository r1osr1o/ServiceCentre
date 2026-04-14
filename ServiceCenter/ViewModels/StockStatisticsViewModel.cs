namespace ServiceCenter.ViewModels
{
    public class StockStatisticsViewModel
    {
        public int TotalIncoming { get; set; }
        public int TotalOutgoing { get; set; }
        public int CurrentStock { get; set; }
        public int LastMonthIncoming { get; set; }
        public int LastMonthOutgoing { get; set; }
    }
}