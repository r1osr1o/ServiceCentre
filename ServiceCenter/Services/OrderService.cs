using Microsoft.EntityFrameworkCore;
using ServiceCenter.Data;
using ServiceCenter.Models;
using ServiceCenter.ViewModels;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceCenter.Services
{
    public class OrderService : IOrderService
    {
        private readonly ServiceCenterDbContext _context;

        public OrderService(ServiceCenterDbContext context)
        {
            _context = context;
        }

        public async Task<Order> CreateOrderAsync(OrderCreateViewModel model, int employeeId)
        {
            // Создание клиента
            Client client;
            if (model.ClientId.HasValue)
            {
                client = await _context.Clients.FindAsync(model.ClientId);
            }
            else
            {
                client = new Client
                {
                    FullName = model.ClientFullName,
                    Phone = model.ClientPhone,
                    Email = model.ClientEmail,
                    CreatedAt = DateTime.Now,
                    CreatedBy = employeeId
                };
                _context.Clients.Add(client);
                await _context.SaveChangesAsync();
            }

            // Создание устройства
            Device device;
            if (model.DeviceId.HasValue)
            {
                device = await _context.Devices.FindAsync(model.DeviceId);
            }
            else
            {
                device = new Device
                {
                    ClientId = client.Id,
                    Type = model.DeviceType,
                    Brand = model.DeviceBrand,
                    Model = model.DeviceModel,
                    SerialNumber = model.SerialNumber,
                    Imei = model.Imei,
                    Equipment = model.Equipment,
                    CreatedAt = DateTime.Now
                };
                _context.Devices.Add(device);
                await _context.SaveChangesAsync();
            }

            // Создание заказа
            var orderNumber = await GenerateOrderNumberAsync();
            var order = new Order
            {
                OrderNumber = orderNumber,
                ClientId = client.Id,
                DeviceId = device.Id,
                IssueDescription = model.IssueDescription,
                EstimatedCost = model.EstimatedCost,
                CreatedAt = DateTime.Now,
                CreatedBy = employeeId,
                Status = "Принят"
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Добавление позиций
            foreach (var item in model.Items)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ItemType = item.Type,
                    Name = item.Name,
                    Quantity = item.Quantity,
                    Price = item.Price,
                    SparePartId = item.SparePartId
                };
                _context.OrderItems.Add(orderItem);
            }

            // История статуса
            _context.OrderStatusHistories.Add(new OrderStatusHistory
            {
                OrderId = order.Id,
                Status = "Принят",
                EmployeeId = employeeId,
                Comment = "Заказ создан"
            });

            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<Order> UpdateOrderStatusAsync(int orderId, string status, string comment, int employeeId)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null) return null;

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
                Comment = comment ?? $"Статус изменен с {oldStatus} на {status}"
            });

            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<Order> AddOrderItemAsync(int orderId, OrderItemViewModel item)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null) return null;

            var orderItem = new OrderItem
            {
                OrderId = orderId,
                ItemType = item.Type,
                Name = item.Name,
                Quantity = item.Quantity,
                Price = item.Price,
                SparePartId = item.SparePartId
            };

            _context.OrderItems.Add(orderItem);
            await _context.SaveChangesAsync();

            // Пересчет общей стоимости
            order.TotalCost = await CalculateOrderTotalAsync(orderId);
            await _context.SaveChangesAsync();

            return order;
        }

        public async Task<Order> RemoveOrderItemAsync(int orderItemId)
        {
            var orderItem = await _context.OrderItems.FindAsync(orderItemId);
            if (orderItem == null) return null;

            var orderId = orderItem.OrderId;
            _context.OrderItems.Remove(orderItem);
            await _context.SaveChangesAsync();

            var order = await _context.Orders.FindAsync(orderId);
            if (order != null)
            {
                order.TotalCost = await CalculateOrderTotalAsync(orderId);
                await _context.SaveChangesAsync();
            }

            return order;
        }

        public async Task<decimal> CalculateOrderTotalAsync(int orderId)
        {
            return await _context.OrderItems
                .Where(i => i.OrderId == orderId)
                .SumAsync(i => i.Price * i.Quantity);
        }

        public async Task<string> GenerateOrderNumberAsync()
        {
            var lastOrder = await _context.Orders
                .OrderByDescending(o => o.Id)
                .FirstOrDefaultAsync();

            int nextNumber = (lastOrder != null ? int.Parse(lastOrder.OrderNumber.Substring(1)) + 1 : 1);
            return $"#{nextNumber:D5}";
        }
    }
}