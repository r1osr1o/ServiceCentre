using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using ServiceCenter.Models;
using System;
using System.Linq;

namespace ServiceCenter.Data
{
    public static class SeedData
    {
        public static void Initialize(IApplicationBuilder app)
        {
            using (var scope = app.ApplicationServices.CreateScope())
            {
                var context = scope.ServiceProvider.GetService<ServiceCenterDbContext>();

                if (context == null) return;

                // Применяем миграции
                context.Database.EnsureCreated();

                // Добавляем администратора, если его нет
                if (!context.Employees.Any())
                {
                    context.Employees.Add(new Employee
                    {
                        Email = "admin@service.ru",
                        PasswordHash = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("admin123")),
                        FullName = "Админ Админов",
                        Phone = "+7 (999) 111-22-33",
                        Role = "Admin",
                        HireDate = DateTime.Now,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    });
                    context.SaveChanges();
                }
            }
        }
    }
}