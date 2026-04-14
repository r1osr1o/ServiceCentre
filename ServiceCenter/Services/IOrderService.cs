using ServiceCenter.Models;
using ServiceCenter.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceCenter.Services
{
    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(OrderCreateViewModel model, int employeeId);
        Task<Order> UpdateOrderStatusAsync(int orderId, string status, string comment, int employeeId);
        Task<Order> AddOrderItemAsync(int orderId, OrderItemViewModel item);
        Task<Order> RemoveOrderItemAsync(int orderItemId);
        Task<decimal> CalculateOrderTotalAsync(int orderId);
        Task<string> GenerateOrderNumberAsync();
    }
}