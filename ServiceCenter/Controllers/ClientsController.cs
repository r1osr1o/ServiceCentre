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
    // ✅ Доступ для Admin, Manager, Engineer
    [Authorize(Roles = "Admin,Manager,Engineer")]
    public class ClientsController : Controller
    {
        private readonly ServiceCenterDbContext _context;

        public ClientsController(ServiceCenterDbContext context)
        {
            _context = context;
        }

        // GET: /Clients
        public async Task<IActionResult> Index(string search = null)
        {
            var userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
            var userId = GetCurrentUserId();

            IQueryable<Client> query = _context.Clients;

            // Инженер видит только клиентов, у которых есть заказы с ним
            if (userRole == "Engineer")
            {
                var clientIds = await _context.Orders
                    .Where(o => o.EngineerId == userId)
                    .Select(o => o.ClientId)
                    .Distinct()
                    .ToListAsync();

                query = query.Where(c => clientIds.Contains(c.Id));
            }

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(c => c.FullName.Contains(search) ||
                                         c.Phone.Contains(search) ||
                                         c.Email.Contains(search));
            }

            var clients = await query
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new ClientViewModel
                {
                    Id = c.Id,
                    FullName = c.FullName,
                    Phone = c.Phone,
                    Email = c.Email,
                    Notes = c.Notes,
                    CreatedAt = c.CreatedAt,
                    TotalOrders = _context.Orders.Count(o => o.ClientId == c.Id),
                    TotalSpent = _context.Orders.Where(o => o.ClientId == c.Id && o.Status == "Выдан")
                        .Sum(o => o.TotalCost ?? 0)
                }).ToListAsync();

            return View(clients);
        }

        // GET: /Clients/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
            var userId = GetCurrentUserId();

            var client = await _context.Clients
                .Include(c => c.Devices)
                .Include(c => c.Orders)
                    .ThenInclude(o => o.Device)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (client == null)
            {
                return NotFound();
            }

            // Инженер видит только если у него есть заказы с этим клиентом
            if (userRole == "Engineer")
            {
                var hasOrders = await _context.Orders
                    .AnyAsync(o => o.ClientId == id && o.EngineerId == userId);

                if (!hasOrders)
                {
                    return RedirectToAction("AccessDenied", "Account");
                }
            }

            var viewModel = new ClientViewModel
            {
                Id = client.Id,
                FullName = client.FullName,
                Phone = client.Phone,
                Email = client.Email,
                Notes = client.Notes,
                CreatedAt = client.CreatedAt,
                TotalOrders = client.Orders.Count,
                TotalSpent = client.Orders.Where(o => o.Status == "Выдан").Sum(o => o.TotalCost ?? 0),
                ActiveOrders = client.Orders.Count(o => o.Status != "Выдан" && o.Status != "Отменен"),
                Devices = client.Devices.Select(d => new DeviceViewModel
                {
                    Id = d.Id,
                    Type = d.Type,
                    Brand = d.Brand,
                    Model = d.Model,
                    SerialNumber = d.SerialNumber,
                    Imei = d.Imei,
                    CreatedAt = d.CreatedAt,
                    OrdersCount = _context.Orders.Count(o => o.DeviceId == d.Id),
                    LastOrderStatus = _context.Orders.Where(o => o.DeviceId == d.Id)
                        .OrderByDescending(o => o.CreatedAt)
                        .Select(o => o.Status)
                        .FirstOrDefault()
                }).ToList(),
                RecentOrders = client.Orders.OrderByDescending(o => o.CreatedAt).Take(5).Select(o => new OrderSummaryViewModel
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    Status = o.Status,
                    StatusColor = GetStatusColor(o.Status),
                    CreatedAt = o.CreatedAt,
                    TotalCost = o.TotalCost,
                    DeviceName = o.Device.Brand + " " + o.Device.Model
                }).ToList()
            };

            return View(viewModel);
        }

        // GET: /Clients/Create
        [Authorize(Roles = "Admin,Manager")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Clients/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Create(ClientViewModel model)
        {
            try
            {
                // Отладка
                System.Diagnostics.Debug.WriteLine("=== CREATE CLIENT ===");
                System.Diagnostics.Debug.WriteLine($"FullName: {model.FullName}");
                System.Diagnostics.Debug.WriteLine($"Phone: {model.Phone}");
                System.Diagnostics.Debug.WriteLine($"Email: {model.Email}");

                // Убираем валидацию для необязательных полей
                ModelState.Remove("CreatedBy");
                ModelState.Remove("RecentOrders");
                ModelState.Remove("Devices");
                ModelState.Remove("TotalOrders");
                ModelState.Remove("TotalSpent");
                ModelState.Remove("ActiveOrders");
                ModelState.Remove("CreatedAt");
                ModelState.Remove("Id");

                if (!ModelState.IsValid)
                {
                    foreach (var key in ModelState.Keys)
                    {
                        foreach (var error in ModelState[key].Errors)
                        {
                            System.Diagnostics.Debug.WriteLine($"Validation error in {key}: {error.ErrorMessage}");
                            TempData["ErrorMessage"] = $"Ошибка в поле {key}: {error.ErrorMessage}";
                        }
                    }
                    return View(model);
                }

                var client = new Client
                {
                    FullName = model.FullName,
                    Phone = model.Phone,
                    Email = model.Email ?? "",
                    Notes = model.Notes ?? "",
                    CreatedAt = DateTime.Now,
                    CreatedBy = GetCurrentUserId(),
                    PasswordHash = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("default123"))
                };

                System.Diagnostics.Debug.WriteLine($"Client object created: {client.FullName}, CreatedBy={client.CreatedBy}");

                _context.Clients.Add(client);
                await _context.SaveChangesAsync();

                System.Diagnostics.Debug.WriteLine($"Client saved successfully! ID: {client.Id}");
                TempData["SuccessMessage"] = $"Клиент {client.FullName} успешно добавлен!";
                return RedirectToAction(nameof(Details), new { id = client.Id });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR: {ex.Message}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Inner error: {ex.InnerException.Message}");
                    TempData["ErrorMessage"] = $"Ошибка: {ex.InnerException.Message}";
                }
                else
                {
                    TempData["ErrorMessage"] = $"Ошибка: {ex.Message}";
                }
                return View(model);
            }
        }
        // GET: /Clients/Edit/5 (только Admin и Manager)
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Edit(int id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null)
            {
                return NotFound();
            }

            var model = new ClientViewModel
            {
                Id = client.Id,
                FullName = client.FullName,
                Phone = client.Phone,
                Email = client.Email,
                Notes = client.Notes
            };

            return View(model);
        }

        // POST: /Clients/Edit/5 (только Admin и Manager)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Edit(int id, ClientViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var client = await _context.Clients.FindAsync(id);
            if (client == null)
            {
                return NotFound();
            }

            client.FullName = model.FullName;
            client.Phone = model.Phone;
            client.Email = model.Email;
            client.Notes = model.Notes;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Данные клиента {client.FullName} обновлены";
            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: /Clients/Delete/5 (только Admin)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var client = await _context.Clients
                .Include(c => c.Orders)
                .Include(c => c.Devices)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (client != null)
            {
                if (client.Orders.Any(o => o.Status != "Выдан" && o.Status != "Отменен"))
                {
                    TempData["ErrorMessage"] = "Нельзя удалить клиента с активными заказами";
                    return RedirectToAction(nameof(Details), new { id });
                }

                _context.Clients.Remove(client);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Клиент {client.FullName} удален";
            }

            return RedirectToAction(nameof(Index));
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