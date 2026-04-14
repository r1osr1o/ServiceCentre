using ServiceCenter.Models;
using ServiceCenter.ViewModels;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceCenter.Data.Repositories
{
    public interface IStockOperationRepository : IRepository<StockOperation>
    {
        Task<IEnumerable<StockOperation>> GetOperationsBySparePartAsync(int sparePartId);
        Task<IEnumerable<StockOperation>> GetOperationsByDateRangeAsync(DateTime from, DateTime to);
        Task<StockStatisticsViewModel> GetStockStatisticsAsync();
    }
}