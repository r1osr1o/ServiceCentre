using Microsoft.EntityFrameworkCore;
using ServiceCenter.Models;
using ServiceCenter.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceCenter.Data.Repositories
{
    public class OrderRepository : Repository<Order>, IOrderRepository
    {
        public OrderRepository(ServiceCenterDbContext context) : base(context)
        {
        }

        public async Task<Order> GetOrderWithDetailsAsync(int id)
        {
            return await _context.Orders
                .Include(o => o.Client)
                .Include(o => o.Device)
                .Include(o => o.Creator)
                .Include(o => o.Engineer)
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.SparePart)
                .Include(o => o.StatusHistories)
                    .ThenInclude(h => h.Employee)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<IEnumerable<Order>> GetOrdersFilteredAsync(string status, string search)
        {
            var query = _context.Orders
                .Include(o => o.Client)
                .Include(o => o.Device)
                .Include(o => o.Engineer)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status) && status != "all")
            {
                query = query.Where(o => o.Status == status);
            }

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(o => o.OrderNumber.Contains(search) ||
                                         o.Client.FullName.Contains(search) ||
                                         o.Device.Model.Contains(search));
            }

            return await query.OrderByDescending(o => o.CreatedAt).ToListAsync();
        }

        public async Task<IEnumerable<Order>> GetOrdersByClientAsync(int clientId)
        {
            return await _context.Orders
                .Where(o => o.ClientId == clientId)
                .Include(o => o.Device)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Order>> GetOrdersByEngineerAsync(int engineerId)
        {
            return await _context.Orders
                .Where(o => o.EngineerId == engineerId)
                .Include(o => o.Client)
                .Include(o => o.Device)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task UpdateOrderStatusAsync(int orderId, string status, string comment, int employeeId)
        {
            var order = await GetByIdAsync(orderId);
            if (order != null)
            {
                var oldStatus = order.Status;
                order.Status = status;
                order.UpdatedAt = DateTime.Now;

                if (status == "Выдан")
                {
                    order.CompletedAt = DateTime.Now;
                }

                _context.OrderStatusHistories.Add(new OrderStatusHistory
                {
                    OrderId = orderId,
                    Status = status,
                    EmployeeId = employeeId,
                    Comment = comment ?? $"Статус изменен с {oldStatus} на {status}",
                    ChangedAt = DateTime.Now
                });

                await _context.SaveChangesAsync();
            }
        }

        public async Task<OrderStatisticsViewModel> GetOrderStatisticsAsync()
        {
            var today = DateTime.Today;
            var startOfMonth = new DateTime(today.Year, today.Month, 1);

            return new OrderStatisticsViewModel
            {
                TotalOrders = await _context.Orders.CountAsync(),
                ActiveOrders = await _context.Orders.CountAsync(o => o.Status != "Выдан" && o.Status != "Отменен"),
                CompletedToday = await _context.Orders.CountAsync(o => o.CompletedAt.HasValue && o.CompletedAt.Value.Date == today),
                CompletedThisMonth = await _context.Orders.CountAsync(o => o.CompletedAt.HasValue && o.CompletedAt.Value >= startOfMonth),
                RevenueToday = await _context.Orders
                    .Where(o => o.CompletedAt.HasValue && o.CompletedAt.Value.Date == today)
                    .SumAsync(o => o.TotalCost ?? 0),
                RevenueThisMonth = await _context.Orders
                    .Where(o => o.CompletedAt.HasValue && o.CompletedAt.Value >= startOfMonth)
                    .SumAsync(o => o.TotalCost ?? 0)
            };
        }

        public Task<IEnumerable<Order>> GetOrdersFilteredAsync(string status, string search, int? engineerId = null)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Order>> GetActiveOrdersAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Order> GetByOrderNumberAsync(string orderNumber)
        {
            throw new NotImplementedException();
        }

        public Task<string> GenerateOrderNumberAsync()
        {
            throw new NotImplementedException();
        }

        public Task<decimal> GetTotalRevenueAsync(DateTime from, DateTime to)
        {
            throw new NotImplementedException();
        }
    }
}