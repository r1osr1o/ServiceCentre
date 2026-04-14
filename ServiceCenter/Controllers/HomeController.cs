using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceCenter.Data;
using ServiceCenter.ViewModels;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceCenter.Controllers
{
    [Authorize(Roles = "Admin,Manager,Engineer,Warehouse")]
    public class HomeController : Controller
    {
        private readonly ServiceCenterDbContext _context;

        public HomeController(ServiceCenterDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;
            var startOfMonth = new DateTime(today.Year, today.Month, 1);

            var viewModel = new DashboardViewModel
            {
                // Общая статистика
                ActiveOrdersCount = await _context.Orders.CountAsync(o => o.Status != "Выдан" && o.Status != "Отменен"),
                CompletedOrdersCount = await _context.Orders.CountAsync(o => o.Status == "Выдан"),
                CancelledOrdersCount = await _context.Orders.CountAsync(o => o.Status == "Отменен"),
                TotalOrdersCount = await _context.Orders.CountAsync(),

                // Статистика за сегодня
                TodayOrdersCount = await _context.Orders.CountAsync(o => o.CreatedAt.Date == today),
                TodayCompletedCount = await _context.Orders.CountAsync(o => o.Status == "Выдан" && o.CompletedAt.Value.Date == today),
                TodayRevenue = await _context.Orders
                    .Where(o => o.Status == "Выдан" && o.CompletedAt.Value.Date == today)
                    .SumAsync(o => o.TotalCost ?? 0),

                // Статистика за месяц
                MonthOrdersCount = await _context.Orders.CountAsync(o => o.CreatedAt >= startOfMonth),
                MonthCompletedCount = await _context.Orders.CountAsync(o => o.Status == "Выдан" && o.CompletedAt.Value >= startOfMonth),
                MonthRevenue = await _context.Orders
                    .Where(o => o.Status == "Выдан" && o.CompletedAt.Value >= startOfMonth)
                    .SumAsync(o => o.TotalCost ?? 0),

                // Заказы по статусам
                NewOrdersCount = await _context.Orders.CountAsync(o => o.Status == "Принят"),
                DiagnosticCount = await _context.Orders.CountAsync(o => o.Status == "Диагностика"),
                RepairCount = await _context.Orders.CountAsync(o => o.Status == "В ремонте"),
                WaitingPartsCount = await _context.Orders.CountAsync(o => o.Status == "Ожидает запчасти"),
                ReadyCount = await _context.Orders.CountAsync(o => o.Status == "Готов"),

                // Последние заказы
                RecentOrders = await _context.Orders
                    .Include(o => o.Client)
                    .Include(o => o.Device)
                    .OrderByDescending(o => o.CreatedAt)
                    .Take(10)
                    .Select(o => new RecentOrderViewModel
                    {
                        Id = o.Id,
                        OrderNumber = o.OrderNumber,
                        ClientName = o.Client.FullName,
                        DeviceName = o.Device.Brand + " " + o.Device.Model,
                        Status = o.Status,
                        StatusColor = GetStatusColor(o.Status),
                        TotalCost = o.TotalCost,
                        CreatedAt = o.CreatedAt
                    }).ToListAsync(),

                // Низкий запас запчастей
                LowStockItems = await _context.SpareParts
                    .Where(s => s.Quantity <= s.MinQuantity)
                    .Take(5)
                    .Select(s => new LowStockViewModel
                    {
                        Id = s.Id,
                        Name = s.Name,
                        Article = s.Article,
                        Quantity = s.Quantity,
                        MinQuantity = s.MinQuantity
                    }).ToListAsync()
            };

            return View(viewModel);
        }

        private static string GetStatusColor(string status)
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