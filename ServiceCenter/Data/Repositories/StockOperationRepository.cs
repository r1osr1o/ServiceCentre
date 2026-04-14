using Microsoft.EntityFrameworkCore;
using ServiceCenter.Models;
using ServiceCenter.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceCenter.Data.Repositories
{
    public class StockOperationRepository : Repository<StockOperation>, IStockOperationRepository
    {
        public StockOperationRepository(ServiceCenterDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<StockOperation>> GetOperationsBySparePartAsync(int sparePartId)
        {
            return await _dbSet
                .Where(o => o.SparePartId == sparePartId)
                .Include(o => o.Employee)
                .Include(o => o.Order)
                .OrderByDescending(o => o.OperationDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<StockOperation>> GetOperationsByDateRangeAsync(DateTime from, DateTime to)
        {
            return await _dbSet
                .Where(o => o.OperationDate >= from && o.OperationDate <= to)
                .Include(o => o.SparePart)
                .Include(o => o.Employee)
                .OrderByDescending(o => o.OperationDate)
                .ToListAsync();
        }

        public async Task<StockStatisticsViewModel> GetStockStatisticsAsync()
        {
            var totalIncoming = await _dbSet
                .Where(o => o.OperationType == "Приход")
                .SumAsync(o => o.Quantity);

            var totalOutgoing = await _dbSet
                .Where(o => o.OperationType == "Расход")
                .SumAsync(o => o.Quantity);

            return new StockStatisticsViewModel
            {
                TotalIncoming = totalIncoming,
                TotalOutgoing = totalOutgoing,
                CurrentStock = totalIncoming - totalOutgoing,
                LastMonthIncoming = await _dbSet
                    .Where(o => o.OperationType == "Приход" && o.OperationDate >= DateTime.Now.AddMonths(-1))
                    .SumAsync(o => o.Quantity),
                LastMonthOutgoing = await _dbSet
                    .Where(o => o.OperationType == "Расход" && o.OperationDate >= DateTime.Now.AddMonths(-1))
                    .SumAsync(o => o.Quantity)
            };
        }
    }
}