using Microsoft.EntityFrameworkCore;
using ServiceCenter.Data;
using ServiceCenter.Models;
using ServiceCenter.ViewModels;
using System;
using System.Threading.Tasks;

namespace ServiceCenter.Services
{
    public class AuthService : IAuthService
    {
        private readonly ServiceCenterDbContext _context;

        public AuthService(ServiceCenterDbContext context)
        {
            _context = context;
        }

        public async Task<AuthResult> LoginAsync(LoginViewModel model)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Email == model.Email && e.IsActive);

            if (employee != null && VerifyPassword(model.Password, employee.PasswordHash))
            {
                employee.LastLogin = DateTime.Now;
                await _context.SaveChangesAsync();

                return new AuthResult
                {
                    Success = true,
                    UserType = "Employee",
                    UserId = employee.Id,
                    FullName = employee.FullName,
                    Role = employee.Role,
                    RedirectUrl = "/Home/Index"
                };
            }

            var client = await _context.Clients
                .FirstOrDefaultAsync(c => c.Email == model.Email);

            if (client != null && VerifyPassword(model.Password, client.PasswordHash))
            {
                return new AuthResult
                {
                    Success = true,
                    UserType = "Client",
                    UserId = client.Id,
                    FullName = client.FullName,
                    Role = "Client",
                    RedirectUrl = "/Client/Index"
                };
            }

            return new AuthResult
            {
                Success = false,
                Message = "Неверный email или пароль"
            };
        }

        public async Task<AuthResult> RegisterAsync(RegisterViewModel model)
        {
            var existingClient = await _context.Clients
                .FirstOrDefaultAsync(c => c.Email == model.Email);

            if (existingClient != null)
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "Пользователь с таким email уже существует"
                };
            }

            var client = new Client
            {
                FullName = $"{model.FirstName} {model.LastName}",
                Email = model.Email,
                Phone = model.Phone,
                PasswordHash = HashPassword(model.Password),
                CreatedAt = DateTime.Now
            };

            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            return new AuthResult
            {
                Success = true,
                UserType = "Client",
                UserId = client.Id,
                FullName = client.FullName,
                Role = "Client",
                RedirectUrl = "/Client/Index",
                Message = "Регистрация прошла успешно!"
            };
        }

        public Task LogoutAsync()
        {
            return Task.CompletedTask;
        }

        public string HashPassword(string password)
        {
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
        }

        public bool VerifyPassword(string password, string hash)
        {
            return HashPassword(password) == hash;
        }
    }
}