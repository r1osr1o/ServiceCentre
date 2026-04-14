using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceCenter.Data;
using ServiceCenter.Models;
using ServiceCenter.ViewModels;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceCenter.Controllers
{
    [Authorize(Roles = "Client")]
    public class ClientController : Controller
    {
        private readonly ServiceCenterDbContext _context;

        public ClientController(ServiceCenterDbContext context)
        {
            _context = context;
        }

        // GET: /Client/Index
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();

            var client = await _context.Clients
                .Include(c => c.Devices)
                .Include(c => c.Orders)
                    .ThenInclude(o => o.Device)
                .FirstOrDefaultAsync(c => c.Id == userId);

            if (client == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var viewModel = new ClientDashboardViewModel
            {
                FullName = client.FullName,
                ActiveOrdersCount = client.Orders.Count(o => o.Status != "Выдан" && o.Status != "Отменен"),
                CompletedOrdersCount = client.Orders.Count(o => o.Status == "Выдан"),
                DevicesCount = client.Devices.Count,
                RecentOrders = client.Orders
                    .OrderByDescending(o => o.CreatedAt)
                    .Take(5)
                    .Select(o => new OrderSummaryViewModel
                    {
                        Id = o.Id,
                        OrderNumber = o.OrderNumber,
                        Status = o.Status,
                        StatusColor = GetStatusColorStatic(o.Status),  // ← используем статический метод
                        CreatedAt = o.CreatedAt,
                        TotalCost = o.TotalCost,
                        DeviceName = o.Device.Brand + " " + o.Device.Model
                    }).ToList(),
                Devices = client.Devices.Select(d => new DeviceViewModel
                {
                    Id = d.Id,
                    Type = d.Type,
                    Brand = d.Brand,
                    Model = d.Model,
                    SerialNumber = d.SerialNumber,
                    Imei = d.Imei,
                    CreatedAt = d.CreatedAt
                }).ToList()
            };

            return View(viewModel);
        }

        // GET: /Client/MyOrders
        public async Task<IActionResult> MyOrders()
        {
            var userId = GetCurrentUserId();

            var orders = await _context.Orders
                .Where(o => o.ClientId == userId)
                .Include(o => o.Device)
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new OrderSummaryViewModel
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    Status = o.Status,
                    StatusColor = GetStatusColorStatic(o.Status),  // ← используем статический метод
                    CreatedAt = o.CreatedAt,
                    TotalCost = o.TotalCost,
                    DeviceName = o.Device.Brand + " " + o.Device.Model
                }).ToListAsync();

            return View(orders);
        }

        // GET: /Client/MyDevices
        public async Task<IActionResult> MyDevices()
        {
            var userId = GetCurrentUserId();

            if (userId == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            var devices = await _context.Devices
                .Where(d => d.ClientId == userId)
                .OrderByDescending(d => d.CreatedAt)
                .ToListAsync();

            // Преобразуем в ViewModel
            var deviceViewModels = devices.Select(d => new DeviceViewModel
            {
                Id = d.Id,
                Type = d.Type,
                Brand = d.Brand,
                Model = d.Model,
                SerialNumber = d.SerialNumber,
                Imei = d.Imei,
                Appearance = d.Appearance,
                Equipment = d.Equipment,
                CreatedAt = d.CreatedAt
            }).ToList();

            return View(deviceViewModels);
        }

        // GET: /Client/Profile
        public IActionResult Profile()
        {
            return View();
        }

        // GET: /Client/OrderDetails/5
        public async Task<IActionResult> OrderDetails(int id)
        {
            var userId = GetCurrentUserId();

            var order = await _context.Orders
                .Where(o => o.Id == id && o.ClientId == userId)
                .Include(o => o.Client)
                .Include(o => o.Device)
                .Include(o => o.OrderItems)
                .Include(o => o.StatusHistories)
                .FirstOrDefaultAsync();

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateOrder(int deviceId, string issueDescription, string comment)
        {
            try
            {
                var userId = GetCurrentUserId();

                if (userId == 0)
                {
                    TempData["ErrorMessage"] = "Пользователь не авторизован";
                    return RedirectToAction("Login", "Account");
                }

                var device = await _context.Devices
                    .FirstOrDefaultAsync(d => d.Id == deviceId && d.ClientId == userId);

                if (device == null)
                {
                    TempData["ErrorMessage"] = "Устройство не найдено";
                    return RedirectToAction("CreateOrder");
                }

                var orderNumber = GenerateOrderNumber();

                // 1. СОЗДАЕМ ЗАКАЗ
                var order = new Order
                {
                    OrderNumber = orderNumber,
                    ClientId = userId,
                    DeviceId = deviceId,
                    IssueDescription = issueDescription,
                    Status = "Принят",
                    CreatedAt = DateTime.Now,
                    CreatedBy = userId,
                    DiagnosisResult = "",
                    MasterComment = comment ?? "",
                    EstimatedCost = 0,
                    TotalCost = 0,
                    UpdatedAt = DateTime.Now,
                    CompletedAt = null,
                    EngineerId = null,
                    WarrantyDays = 14
                };

                // 2. ДОБАВЛЯЕМ ЗАКАЗ В КОНТЕКСТ
                _context.Orders.Add(order);

                // 3. СОХРАНЯЕМ ЗАКАЗ (ЗДЕСЬ order.Id ПОЛУЧАЕТ ЗНАЧЕНИЕ)
                var saveResult = await _context.SaveChangesAsync();

                // Отладка
                System.Diagnostics.Debug.WriteLine($"Заказ сохранен. Id: {order.Id}, SaveResult: {saveResult}");

                // 4. ПРОВЕРЯЕМ, ЧТО ЗАКАЗ СОХРАНИЛСЯ
                if (order.Id == 0)
                {
                    TempData["ErrorMessage"] = "Ошибка при сохранении заказа";
                    return RedirectToAction("CreateOrder");
                }

                // 5. ДОБАВЛЯЕМ ИСТОРИЮ СТАТУСОВ
                var history = new OrderStatusHistory
                {
                    OrderId = order.Id,
                    Status = "Принят",
                    EmployeeId = 1,  // ID администратора
                    Comment = "Заказ создан клиентом",
                    ChangedAt = DateTime.Now
                };

                _context.OrderStatusHistories.Add(history);

                // 6. СОХРАНЯЕМ ИСТОРИЮ
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Заказ #{orderNumber} успешно создан!";
                return RedirectToAction("MyOrders");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ОШИБКА: {ex.Message}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Внутренняя ошибка: {ex.InnerException.Message}");
                    TempData["ErrorMessage"] = $"Ошибка: {ex.InnerException.Message}";
                }
                else
                {
                    TempData["ErrorMessage"] = $"Ошибка: {ex.Message}";
                }
                return RedirectToAction("CreateOrder");
            }
        }
        private string GenerateOrderNumber()
{
    var lastOrder = _context.Orders.OrderByDescending(o => o.Id).FirstOrDefault();
    int nextNumber = (lastOrder != null ? int.Parse(lastOrder.OrderNumber.Substring(1)) + 1 : 1);
    return $"#{nextNumber:D5}";
}
        // GET: /Client/CreateOrder
        [HttpGet]
        public async Task<IActionResult> CreateOrder(int? deviceId)
        {
            var userId = GetCurrentUserId();

            // Получаем все устройства текущего пользователя
            var devices = await _context.Devices
                .Where(d => d.ClientId == userId)
                .Select(d => new DeviceViewModel
                {
                    Id = d.Id,
                    Brand = d.Brand,
                    Model = d.Model,
                    Type = d.Type
                }).ToListAsync();

            ViewBag.Devices = devices;
            ViewBag.SelectedDeviceId = deviceId;

            return View();
        }


        // GET: /Client/AddDevice
        [HttpGet]
        public IActionResult AddDevice()
        {
            return View(new AddDeviceViewModel());
        }

        // POST: /Client/AddDevice
        [HttpPost]
        
        [HttpPost]
        public async Task<IActionResult> AddDeviceDirect()
        {
            // Читаем данные напрямую из Request.Form
            var type = Request.Form["Type"].ToString();
            var brand = Request.Form["Brand"].ToString();
            var model = Request.Form["Model"].ToString();
            var serialNumber = Request.Form["SerialNumber"].ToString();
            var imei = Request.Form["Imei"].ToString();
            var appearance = Request.Form["Appearance"].ToString();
            var equipment = Request.Form["Equipment"].ToString();

            // Отладка
            System.Diagnostics.Debug.WriteLine($"ПРЯМОЕ ЧТЕНИЕ - Type: {type}, Brand: {brand}, Model: {model}");

            var userId = GetCurrentUserId();

            if (userId == 0)
            {
                return Content("Ошибка: пользователь не авторизован");
            }

            var device = new Device
            {
                ClientId = userId,
                Type = type,
                Brand = brand,
                Model = model,
                SerialNumber = serialNumber ?? "",
                Imei = imei ?? "",
                Appearance = appearance ?? "",
                Equipment = equipment ?? "",
                Password = "",
                Notes = "",
                CreatedAt = DateTime.Now
            };

            _context.Devices.Add(device);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Устройство {brand} {model} добавлено!";
            return RedirectToAction("MyDevices");
        }


        [HttpGet]
        public async Task<IActionResult> DeleteDevice(int id)
        {
            var userId = GetCurrentUserId();

            var device = await _context.Devices
                .FirstOrDefaultAsync(d => d.Id == id && d.ClientId == userId);

            if (device == null)
            {
                return NotFound();
            }

            _context.Devices.Remove(device);
            await _context.SaveChangesAsync();

            return RedirectToAction("MyDevices");
        }

        // GET: /Client/DeviceOrders/5
        public async Task<IActionResult> DeviceOrders(int id)
        {
            var userId = GetCurrentUserId();

            var device = await _context.Devices
                .FirstOrDefaultAsync(d => d.Id == id && d.ClientId == userId);

            if (device == null)
            {
                return NotFound();
            }

            var orders = await _context.Orders
                .Where(o => o.DeviceId == id)
                .Include(o => o.Device)
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new OrderSummaryViewModel
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    Status = o.Status,
                    StatusColor = GetStatusColorStatic(o.Status),  // ← используем статический метод
                    CreatedAt = o.CreatedAt,
                    TotalCost = o.TotalCost,
                    DeviceName = o.Device.Brand + " " + o.Device.Model
                }).ToListAsync();

            ViewBag.DeviceName = $"{device.Brand} {device.Model}";
            ViewBag.DeviceId = device.Id;
            return View(orders);
        }

        // GET: /Client/UpdateProfile
        [HttpGet]
        public async Task<IActionResult> UpdateProfile()
        {
            var userId = GetCurrentUserId();

            if (userId == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            var client = await _context.Clients.FindAsync(userId);

            if (client == null)
            {
                return NotFound();
            }

            var model = new UpdateProfileViewModel
            {
                FullName = client.FullName,
                Phone = client.Phone,
                Email = client.Email,
            };

            return View(model);
        }

        // POST: /Client/UpdateProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(UpdateProfileViewModel model)
        {
            var userId = GetCurrentUserId();

            if (userId == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var client = await _context.Clients.FindAsync(userId);

            if (client == null)
            {
                return NotFound();
            }

            // Обновляем данные
            client.FullName = model.FullName;
            client.Phone = model.Phone;
            client.Email = model.Email;

            // Если пароль меняется
            if (!string.IsNullOrEmpty(model.NewPassword))
            {
                if (model.NewPassword != model.ConfirmPassword)
                {
                    ModelState.AddModelError("ConfirmPassword", "Пароли не совпадают");
                    return View(model);
                }
                client.PasswordHash = HashPassword(model.NewPassword);
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Профиль успешно обновлен!";
            return RedirectToAction("Profile");
        }

        private string HashPassword(string password)
        {
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
        }


        private int GetCurrentUserId()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userId, out int id) ? id : 0;
        }

        // ✅ СТАТИЧЕСКИЙ МЕТОД (не захватывает экземпляр класса)
        private static string GetStatusColorStatic(string status)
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