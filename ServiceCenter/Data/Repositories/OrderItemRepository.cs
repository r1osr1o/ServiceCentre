using Microsoft.EntityFrameworkCore;
using ServiceCenter.Models;
using ServiceCenter.ViewModels;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceCenter.Data.Repositories
{
    public class OrderItemRepository : Repository<OrderItem>, IOrderItemRepository  // ← ДОЛЖЕН БЫТЬ IOrderItemRepository!
    {
        public OrderItemRepository(ServiceCenterDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<OrderItem>> GetItemsByOrderAsync(int orderId)
        {
            return await _dbSet
                .Where(i => i.OrderId == orderId)
                .Include(i => i.SparePart)
                .ToListAsync();
        }

        public async Task<decimal> GetOrderTotalAsync(int orderId)
        {
            return await _dbSet
                .Where(i => i.OrderId == orderId)
                .SumAsync(i => i.Price * i.Quantity);
        }

        public async Task<IEnumerable<OrderItemStatistics>> GetMostUsedSparePartsAsync(int topCount = 10)
        {
            return await _dbSet
                .Where(i => i.ItemType == "Part" && i.SparePartId.HasValue)
                .GroupBy(i => i.SparePartId)
                .Select(g => new OrderItemStatistics
                {
                    Id = g.Key ?? 0,
                    Name = g.FirstOrDefault().SparePart.Name,
                    TotalQuantity = g.Sum(i => i.Quantity),
                    TotalRevenue = g.Sum(i => i.Price * i.Quantity)
                })
                .OrderByDescending(x => x.TotalQuantity)
                .Take(topCount)
                .ToListAsync();
        }

        public async Task<IEnumerable<OrderItemStatistics>> GetMostPopularServicesAsync(int topCount = 10)
        {
            return await _dbSet
                .Where(i => i.ItemType == "Service")
                .GroupBy(i => i.Name)
                .Select(g => new OrderItemStatistics
                {
                    Name = g.Key,
                    TotalQuantity = g.Sum(i => i.Quantity),
                    TotalRevenue = g.Sum(i => i.Price * i.Quantity)
                })
                .OrderByDescending(x => x.TotalQuantity)
                .Take(topCount)
                .ToListAsync();
        }
    }
}