using ServiceCenter.Models;
using ServiceCenter.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceCenter.Data.Repositories
{
    public interface IOrderRepository : IRepository<Order>
    {
        Task<Order> GetOrderWithDetailsAsync(int id);
        Task<IEnumerable<Order>> GetOrdersFilteredAsync(string status, string search, int? engineerId = null);
        Task<IEnumerable<Order>> GetOrdersByClientAsync(int clientId);
        Task<IEnumerable<Order>> GetOrdersByEngineerAsync(int engineerId);
        Task<IEnumerable<Order>> GetActiveOrdersAsync();
        Task<Order> GetByOrderNumberAsync(string orderNumber);
        Task UpdateOrderStatusAsync(int orderId, string status, string comment, int employeeId);
        Task<OrderStatisticsViewModel> GetOrderStatisticsAsync();
        Task<string> GenerateOrderNumberAsync();
        Task<decimal> GetTotalRevenueAsync(System.DateTime from, System.DateTime to);
    }
}