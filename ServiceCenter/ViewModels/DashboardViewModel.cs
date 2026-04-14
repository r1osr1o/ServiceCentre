
namespace ServiceCenter.ViewModels
{
    public class DashboardViewModel
    {
        // Общая статистика
        public int ActiveOrdersCount { get; set; }
        public int CompletedOrdersCount { get; set; }
        public int CancelledOrdersCount { get; set; }
        public int TotalOrdersCount { get; set; }

        // Статистика за сегодня
        public int TodayOrdersCount { get; set; }
        public int TodayCompletedCount { get; set; }
        public decimal TodayRevenue { get; set; }

        // Статистика за месяц
        public int MonthOrdersCount { get; set; }
        public int MonthCompletedCount { get; set; }
        public decimal MonthRevenue { get; set; }

        // Заказы по статусам
        public int NewOrdersCount { get; set; }
        public int DiagnosticCount { get; set; }
        public int RepairCount { get; set; }
        public int WaitingPartsCount { get; set; }
        public int ReadyCount { get; set; }

        // Списки
        public List<RecentOrderViewModel> RecentOrders { get; set; }
        public List<LowStockViewModel> LowStockItems { get; set; }
    }

    public class RecentOrderViewModel
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; }
        public string ClientName { get; set; }
        public string DeviceName { get; set; }
        public string Status { get; set; }
        public string StatusColor { get; set; }
        public decimal? TotalCost { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class LowStockViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Article { get; set; }
        public int Quantity { get; set; }
        public int MinQuantity { get; set; }
    }
    public class ActiveMasterViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Initials { get; set; }
        public int ActiveORdersCount { get; set; }
        public string Status { get; set; }
    }
}
