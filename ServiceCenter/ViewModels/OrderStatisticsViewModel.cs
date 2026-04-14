using System;
using System.Collections.Generic;

namespace ServiceCenter.ViewModels
{
    public class OrderStatisticsViewModel
    {
        public int TotalOrders { get; set; }
        public int ActiveOrders { get; set; }
        public int CompletedToday { get; set; }
        public int CompletedThisMonth { get; set; }
        public decimal RevenueToday { get; set; }
        public decimal RevenueThisMonth { get; set; }
        public List<OrderStatistic> Statistics { get; set; } = new List<OrderStatistic>();
    }

    public class OrderStatistic
    {
        public DateTime Date { get; set; }
        public decimal Value { get; set; }
        public int Count { get; set; }
    }
}