using ServiceCenter.Models;
using ServiceCenter.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceCenter.Data.Repositories
{
    public interface IOrderItemRepository : IRepository<OrderItem>
    {
        Task<IEnumerable<OrderItem>> GetItemsByOrderAsync(int orderId);
        Task<decimal> GetOrderTotalAsync(int orderId);
        Task<IEnumerable<OrderItemStatistics>> GetMostUsedSparePartsAsync(int topCount = 10);
        Task<IEnumerable<OrderItemStatistics>> GetMostPopularServicesAsync(int topCount = 10);
    }
}