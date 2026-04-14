using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceCenter.Data;
using ServiceCenter.Models;
using ServiceCenter.ViewModels;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ServiceCenter.Controllers
{
    public class AccountController : Controller
    {
        private readonly ServiceCenterDbContext _context;

        public AccountController(ServiceCenterDbContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Поиск сотрудника
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Email == model.Email && e.IsActive);

            if (employee != null)
            {
                // ✅ ПРОВЕРКА, ЧТО ПАРОЛЬ НЕ NULL
                if (string.IsNullOrEmpty(employee.PasswordHash) || !VerifyPassword(model.Password, employee.PasswordHash))
                {
                    ModelState.AddModelError("", "Неверный email или пароль");
                    return View(model);
                }

                await AuthenticateUser(employee.Id.ToString(), employee.Email, employee.FullName, employee.Role);
                employee.LastLogin = DateTime.Now;
                await _context.SaveChangesAsync();

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }
                return RedirectToAction("Index", "Home");
            }

            // Поиск клиента
            var client = await _context.Clients
                .FirstOrDefaultAsync(c => c.Email == model.Email);

            if (client != null)
            {
                // ✅ ПРОВЕРКА, ЧТО КЛИЕНТ СУЩЕСТВУЕТ И ПАРОЛЬ НЕ NULL
                if (client == null || string.IsNullOrEmpty(client.PasswordHash) || !VerifyPassword(model.Password, client.PasswordHash))
                {
                    ModelState.AddModelError("", "Неверный email или пароль");
                    return View(model);
                }

                await AuthenticateClient(client.Id.ToString(), client.Email, client.FullName);

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }
                return RedirectToAction("Index", "Client");
            }

            ModelState.AddModelError("", "Неверный email или пароль");
            return View(model);
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Проверка существующего пользователя
            var existingUser = await _context.Clients
                .FirstOrDefaultAsync(c => c.Email == model.Email);

            if (existingUser != null)
            {
                ModelState.AddModelError("Email", "Пользователь с таким email уже существует");
                return View(model);
            }

            // Создание нового клиента
            var client = new Client
            {
                FullName = $"{model.FirstName} {model.LastName}",
                Email = model.Email,
                Phone = model.Phone,
                Notes = "",
                PasswordHash = HashPassword(model.Password),
                CreatedAt = System.DateTime.Now
            };

            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            // Автоматический вход после регистрации
            await AuthenticateClient(client.Id.ToString(), client.Email, client.FullName);

            TempData["SuccessMessage"] = "Регистрация прошла успешно! Добро пожаловать!";
            return RedirectToAction("Index", "Client");
        }

        
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View(new ForgotPasswordViewModel());
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Email == model.Email);

            var client = await _context.Clients
                .FirstOrDefaultAsync(c => c.Email == model.Email);

            if (employee == null && client == null)
            {
                TempData["SuccessMessage"] = "Если пользователь существует, инструкции по сбросу пароля отправлены на email";
                return RedirectToAction("Login");
            }

            // Здесь должна быть отправка email с токеном сброса пароля
            // Временно просто показываем сообщение
            TempData["SuccessMessage"] = "Инструкции по сбросу пароля отправлены на ваш email";
            return RedirectToAction("Login");
        }

        
        [HttpGet]
        public IActionResult ResetPassword(string token, string email)
        {
            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(email))
            {
                return RedirectToAction("Login");
            }

            var model = new ResetPasswordViewModel
            {
                Token = token,
                Email = email
            };
            return View(model);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Email == model.Email);

            var client = await _context.Clients
                .FirstOrDefaultAsync(c => c.Email == model.Email);

            if (employee != null)
            {
                employee.PasswordHash = HashPassword(model.Password);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Пароль успешно изменен!";
                return RedirectToAction("Login");
            }

            if (client != null)
            {
                client.PasswordHash = HashPassword(model.Password);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Пароль успешно изменен!";
                return RedirectToAction("Login");
            }

            TempData["ErrorMessage"] = "Пользователь не найден";
            return RedirectToAction("Login");
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }

        
        public IActionResult AccessDenied()
        {
            return View();
        }

        // Вспомогательные методы
        private async Task AuthenticateUser(string userId, string email, string fullName, string role)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(email) ||
        string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(role))
            {
                throw new ArgumentException("Не все параметры аутентификации заполнены");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Name, fullName),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Role, role),
                new Claim("UserType", "Employee")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal,
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = System.DateTime.UtcNow.AddDays(7)
                });
        }

        private async Task AuthenticateClient(string clientId, string email, string fullName)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, clientId),
                new Claim(ClaimTypes.Name, fullName),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Role, "Client"),
                new Claim("UserType", "Client")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal,
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = System.DateTime.UtcNow.AddDays(7)
                });
        }

        private string HashPassword(string password)
        {
            
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
        }

        private bool VerifyPassword(string password, string hash)
        {
            return HashPassword(password) == hash;
        }
    }
}