using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceCenter.Data;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceCenter.Controllers
{
    [Authorize(Roles = "Admin,Manager,Engineer,Warehouse")]
    [Route("api/[controller]")]
    [ApiController]
    public class ApiController : ControllerBase
    {
        private readonly ServiceCenterDbContext _context;

        public ApiController(ServiceCenterDbContext context)
        {
            _context = context;
        }

        [HttpGet("statistics")]
        public async Task<IActionResult> GetStatistics()
        {
            var today = DateTime.Today;

            var activeOrders = await _context.Orders.CountAsync(o => o.Status != "Выдан" && o.Status != "Отменен");
            var todayOrders = await _context.Orders.CountAsync(o => o.CreatedAt.Date == today);
            var inProgress = await _context.Orders.CountAsync(o => o.Status == "В ремонте" || o.Status == "Диагностика");
            var ready = await _context.Orders.CountAsync(o => o.Status == "Готов");
            var newOrders = await _context.Orders.CountAsync(o => o.Status == "Принят");
            var diagnostic = await _context.Orders.CountAsync(o => o.Status == "Диагностика");
            var repair = await _context.Orders.CountAsync(o => o.Status == "В ремонте");
            var waiting = await _context.Orders.CountAsync(o => o.Status == "Ожидает запчасти");
            var cancelled = await _context.Orders.CountAsync(o => o.Status == "Отменен");

            var stats = new
            {
                activeOrders,
                todayOrders,
                inProgress,
                ready,
                newOrders,
                diagnostic,
                repair,
                waiting,
                cancelled
            };

            return Ok(stats);
        }

        [HttpGet("orders/recent")]
        public async Task<IActionResult> GetRecentOrders()
        {
            var orders = await _context.Orders
                .Include(o => o.Client)
                .Include(o => o.Device)
                .OrderByDescending(o => o.CreatedAt)
                .Take(10)
                .Select(o => new
                {
                    id = o.Id,
                    orderNumber = o.OrderNumber,
                    clientName = o.Client.FullName,
                    deviceName = o.Device.Brand + " " + o.Device.Model,
                    status = o.Status,
                    statusColor = GetStatusColor(o.Status),
                    totalCost = o.TotalCost,
                    createdAt = o.CreatedAt
                })
                .ToListAsync();

            return Ok(orders);
        }

        private string GetStatusColor(string status)
        {
            return status switch
            {
                "Принят" => "warning",
                "Диагностика" => "info",
                "В ремонте" => "primary",
                "Готов" => "success",
                "Ожидает запчасти" => "secondary",
                "Выдан" => "success",
                "Отменен" => "danger",
                _ => "secondary"
            };
        }
    }
}