using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceCenter.Data;
using ServiceCenter.Models;
using ServiceCenter.ViewModels;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceCenter.Controllers
{
    // ✅ Инженер имеет доступ
    [Authorize(Roles = "Admin,Manager,Engineer")]
    public class OrdersController : Controller
    {
        private readonly ServiceCenterDbContext _context;

        public OrdersController(ServiceCenterDbContext context)
        {
            _context = context;
        }

        // GET: /Orders
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            var userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

            IQueryable<Order> query = _context.Orders
                .Include(o => o.Client)
                .Include(o => o.Device)
                .Include(o => o.Engineer);

            // ✅ Инженер видит ТОЛЬКО СВОИ заказы
            if (userRole == "Engineer")
            {
                query = query.Where(o => o.EngineerId == userId);
            }

            var orders = await query
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new OrderViewModel
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    Status = o.Status,
                    CreatedAt = o.CreatedAt,
                    TotalCost = o.TotalCost,
                    ClientFullName = o.Client.FullName,
                    DeviceBrand = o.Device.Brand,
                    DeviceModel = o.Device.Model,
                    EngineerName = o.Engineer != null ? o.Engineer.FullName : "Не назначен"
                }).ToListAsync();

            return View(orders);
        }

        // GET: /Orders/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var userId = GetCurrentUserId();
            var userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

            var order = await _context.Orders
                .Include(o => o.Client)
                .Include(o => o.Device)
                .Include(o => o.Creator)
                .Include(o => o.Engineer)
                .Include(o => o.OrderItems)
                .Include(o => o.StatusHistories)
                    .ThenInclude(h => h.Employee)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            // ✅ Инженер может видеть ТОЛЬКО СВОИ заказы
            if (userRole == "Engineer" && order.EngineerId != userId)
            {
                TempData["ErrorMessage"] = "У вас нет доступа к этому заказу";
                return RedirectToAction("Index");
            }

            var viewModel = new OrderViewModel
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                Status = order.Status,
                StatusColor = GetStatusColor(order.Status),
                CreatedAt = order.CreatedAt,
                CompletedAt = order.CompletedAt,
                TotalCost = order.TotalCost,
                ClientId = order.Client.Id,
                ClientFullName = order.Client.FullName,
                ClientPhone = order.Client.Phone,
                ClientEmail = order.Client.Email,
                DeviceId = order.Device.Id,
                DeviceType = order.Device.Type,
                DeviceBrand = order.Device.Brand,
                DeviceModel = order.Device.Model,
                SerialNumber = order.Device.SerialNumber,
                IssueDescription = order.IssueDescription,
                DiagnosisResult = order.DiagnosisResult,
                MasterComment = order.MasterComment,
                EstimatedCost = order.EstimatedCost,
                CreatedBy = order.Creator.FullName,
                EngineerName = order.Engineer?.FullName,
                EngineerId = order.EngineerId,
                Items = order.OrderItems.Select(i => new OrderItemViewModel
                {
                    Type = i.ItemType,
                    Name = i.Name,
                    Quantity = i.Quantity,
                    Price = i.Price,
                    SparePartId = i.SparePartId
                }).ToList(),
                StatusHistory = order.StatusHistories.OrderBy(h => h.ChangedAt).Select(h => new OrderStatusHistoryViewModel
                {
                    Status = h.Status,
                    StatusColor = GetStatusColor(h.Status),
                    ChangedAt = h.ChangedAt,
                    ChangedBy = h.Employee.FullName,
                    Comment = h.Comment
                }).ToList()
            };

            return View(viewModel);
        }

        // GET: /Orders/Edit/5 - Инженер может редактировать
        [Authorize(Roles = "Admin,Manager,Engineer")]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = GetCurrentUserId();
            var userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

            var order = await _context.Orders
                .Include(o => o.Client)
                .Include(o => o.Device)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            // ✅ Инженер может редактировать ТОЛЬКО СВОИ заказы
            if (userRole == "Engineer" && order.EngineerId != userId)
            {
                TempData["ErrorMessage"] = "У вас нет доступа к этому заказу";
                return RedirectToAction("Index");
            }

            // Список инженеров для выбора (только для Admin и Manager)
            if (User.IsInRole("Admin") || User.IsInRole("Manager"))
            {
                ViewBag.Engineers = await _context.Employees
                    .Where(e => e.Role == "Engineer" && e.IsActive)
                    .Select(e => new { e.Id, e.FullName })
                    .ToListAsync();
            }

            var model = new OrderEditViewModel
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                ClientId = order.ClientId,
                ClientFullName = order.Client.FullName,
                ClientPhone = order.Client.Phone,
                ClientEmail = order.Client.Email,
                DeviceId = order.DeviceId,
                DeviceBrand = order.Device.Brand,
                DeviceModel = order.Device.Model,
                DeviceType = order.Device.Type,
                SerialNumber = order.Device.SerialNumber,
                Imei = order.Device.Imei,
                IssueDescription = order.IssueDescription,
                Status = order.Status,
                EstimatedCost = order.EstimatedCost,
                TotalCost = order.TotalCost,
                EngineerId = order.EngineerId,
                MasterComment = order.MasterComment,
                DiagnosisResult = order.DiagnosisResult
            };

            return View(model);
        }

        // POST: /Orders/Edit/5 - Инженер может редактировать
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,Engineer")]
        public async Task<IActionResult> Edit(int id, OrderEditViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            var userId = GetCurrentUserId();
            var userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

            if (!ModelState.IsValid)
            {
                if (User.IsInRole("Admin") || User.IsInRole("Manager"))
                {
                    ViewBag.Engineers = await _context.Employees
                        .Where(e => e.Role == "Engineer" && e.IsActive)
                        .Select(e => new { e.Id, e.FullName })
                        .ToListAsync();
                }
                return View(model);
            }

            try
            {
                var order = await _context.Orders
                    .Include(o => o.Client)
                    .Include(o => o.Device)
                    .FirstOrDefaultAsync(o => o.Id == id);

                if (order == null)
                {
                    return NotFound();
                }

                // ✅ Инженер может редактировать ТОЛЬКО СВОИ заказы
                if (userRole == "Engineer" && order.EngineerId != userId)
                {
                    TempData["ErrorMessage"] = "У вас нет доступа к этому заказу";
                    return RedirectToAction("Index");
                }

                var oldStatus = order.Status;

                // Обновляем поля (инженер не может менять EngineerId)
                order.Status = model.Status;
                order.EstimatedCost = model.EstimatedCost;
                order.TotalCost = model.TotalCost;
                order.MasterComment = model.MasterComment;
                order.DiagnosisResult = model.DiagnosisResult;
                order.IssueDescription = model.IssueDescription;
                order.UpdatedAt = DateTime.Now;

                // Только Admin и Manager могут менять EngineerId
                if (User.IsInRole("Admin") || User.IsInRole("Manager"))
                {
                    order.EngineerId = model.EngineerId;
                }

                if (model.Status == "Выдан" && oldStatus != "Выдан")
                {
                    order.CompletedAt = DateTime.Now;
                }

                // Обновляем клиента
                if (order.Client != null)
                {
                    order.Client.FullName = model.ClientFullName;
                    order.Client.Phone = model.ClientPhone;
                    order.Client.Email = model.ClientEmail;
                }

                // Обновляем устройство
                if (order.Device != null)
                {
                    order.Device.Type = model.DeviceType;
                    order.Device.Brand = model.DeviceBrand;
                    order.Device.Model = order.Device.Model;
                    order.Device.SerialNumber = model.SerialNumber ?? "";
                    order.Device.Imei = model.Imei ?? "";
                }

                await _context.SaveChangesAsync();

                // Запись в историю при изменении статуса
                if (oldStatus != model.Status)
                {
                    _context.OrderStatusHistories.Add(new OrderStatusHistory
                    {
                        OrderId = order.Id,
                        Status = model.Status,
                        EmployeeId = GetCurrentUserId(),
                        Comment = $"Статус изменен с {oldStatus} на {model.Status}",
                        ChangedAt = DateTime.Now
                    });
                    await _context.SaveChangesAsync();
                }

                TempData["SuccessMessage"] = $"Заказ {order.OrderNumber} успешно обновлен!";
                return RedirectToAction("Details", new { id = order.Id });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Ошибка: {ex.Message}";
                if (User.IsInRole("Admin") || User.IsInRole("Manager"))
                {
                    ViewBag.Engineers = await _context.Employees
                        .Where(e => e.Role == "Engineer" && e.IsActive)
                        .Select(e => new { e.Id, e.FullName })
                        .ToListAsync();
                }
                return View(model);
            }
        }

        // POST: /Orders/UpdateStatus/5 - Инженер может менять статус
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,Engineer")]
        public async Task<IActionResult> UpdateStatus(int id, string status, string comment)
        {
            var userId = GetCurrentUserId();
            var userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            // ✅ Инженер может менять статус ТОЛЬКО СВОИХ заказов
            if (userRole == "Engineer" && order.EngineerId != userId)
            {
                TempData["ErrorMessage"] = "У вас нет доступа к этому заказу";
                return RedirectToAction("Index");
            }

            var oldStatus = order.Status;
            order.Status = status;
            order.UpdatedAt = DateTime.Now;

            if (status == "Выдан")
            {
                order.CompletedAt = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            _context.OrderStatusHistories.Add(new OrderStatusHistory
            {
                OrderId = order.Id,
                Status = status,
                EmployeeId = GetCurrentUserId(),
                Comment = comment ?? $"Статус изменен с {oldStatus} на {status}",
                ChangedAt = DateTime.Now
            });
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Статус заказа {order.OrderNumber} изменен на '{status}'";
            return RedirectToAction("Details", new { id });
        }

        private int GetCurrentUserId()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userId, out int id) ? id : 0;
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