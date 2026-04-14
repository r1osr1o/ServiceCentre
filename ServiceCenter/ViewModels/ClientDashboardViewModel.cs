using System;
using System.Collections.Generic;

namespace ServiceCenter.ViewModels
{
    public class ClientDashboardViewModel
    {
        public string FullName { get; set; }
        public int ActiveOrdersCount { get; set; }
        public int CompletedOrdersCount { get; set; }
        public int DevicesCount { get; set; }
        public List<OrderSummaryViewModel> RecentOrders { get; set; }
        public List<DeviceViewModel> Devices { get; set; }
    }

    public class OrderDetailsViewModel
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public decimal? TotalCost { get; set; }
        public string DeviceName { get; set; }
        public string IssueDescription { get; set; }
        public string DiagnosisResult { get; set; }
        public List<OrderItemViewModel> Items { get; set; }
        public List<OrderStatusHistoryViewModel> StatusHistory { get; set; }
        public string DiagnosticResult { get; internal set; }
    }

    public class NewOrderViewModel
    {
        public int DeviceId { get; set; }
        public string IssueDescription { get; set; }
    }
}