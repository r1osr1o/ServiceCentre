using System.Collections.Generic;

namespace ServiceCenter.ViewModels
{
    public class SparePartStatisticsViewModel
    {
        public int TotalSpareParts { get; set; }
        public int LowStockCount { get; set; }
        public int CriticalStockCount { get; set; }
        public decimal TotalValue { get; set; }
        public decimal TotalRetailValue { get; set; }

        // ✅ ДОБАВЬТЕ ЭТО СВОЙСТВО
        public List<CategoryStockViewModel> ByCategory { get; set; }
    }

    public class CategoryStockViewModel
    {
        public string Category { get; set; }
        public int Count { get; set; }
        public decimal TotalValue { get; set; }
        public int LowStockCount { get; set; }
    }
}