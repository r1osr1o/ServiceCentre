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
    [Authorize(Roles = "Admin")]
    public class EmployeesController : Controller
    {
        private readonly ServiceCenterDbContext _context;

        public EmployeesController(ServiceCenterDbContext context)
        {
            _context = context;
        }

        // GET: /Employees
        public async Task<IActionResult> Index()
        {
            var employees = await _context.Employees
                .Select(e => new EmployeeViewModel
                {
                    Id = e.Id,
                    FullName = e.FullName,
                    Email = e.Email,
                    Phone = e.Phone,
                    Role = e.Role,
                    HireDate = e.HireDate,
                    IsActive = e.IsActive,
                    LastLogin = e.LastLogin
                })
                .ToListAsync();

            return View(employees);
        }

        // GET: /Employees/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeCreateViewModel model)
        {
            // Отладка - проверяем, что пришло
            Console.WriteLine("=== CREATE EMPLOYEE ===");
            Console.WriteLine($"FullName: '{model?.FullName}'");
            Console.WriteLine($"Email: '{model?.Email}'");
            Console.WriteLine($"Phone: '{model?.Phone}'");
            Console.WriteLine($"Role: '{model?.Role}'");
            Console.WriteLine($"Password: '{model?.Password}'");
            Console.WriteLine($"ModelState.IsValid: {ModelState.IsValid}");

            if (!ModelState.IsValid)
            {
                foreach (var key in ModelState.Keys)
                {
                    var errors = ModelState[key].Errors;
                    foreach (var error in errors)
                    {
                        Console.WriteLine($"Ошибка в поле {key}: {error.ErrorMessage}");
                        TempData["ErrorMessage"] = $"Ошибка в поле {key}: {error.ErrorMessage}";
                    }
                }
                return View(model);
            }

            // Проверка пароля
            if (model.Password != model.ConfirmPassword)
            {
                Console.WriteLine("Пароли не совпадают");
                ModelState.AddModelError("ConfirmPassword", "Пароли не совпадают");
                TempData["ErrorMessage"] = "Пароли не совпадают";
                return View(model);
            }

            // Проверка существующего сотрудника
            var existingEmployee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Email == model.Email);

            if (existingEmployee != null)
            {
                Console.WriteLine("Сотрудник с таким email уже существует");
                ModelState.AddModelError("Email", "Сотрудник с таким email уже существует");
                TempData["ErrorMessage"] = "Сотрудник с таким email уже существует";
                return View(model);
            }

            var employee = new Employee
            {
                Email = model.Email,
                PasswordHash = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(model.Password)),
                FullName = model.FullName,
                Phone = model.Phone,
                Role = model.Role,
                HireDate = DateTime.Now,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            Console.WriteLine($"Сотрудник {employee.FullName} успешно добавлен! ID: {employee.Id}");
            TempData["SuccessMessage"] = $"Сотрудник {employee.FullName} добавлен!";
            return RedirectToAction("Index");
        }

            // GET: /Employees/Edit/5
            [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }

            var model = new EmployeeViewModel
            {
                Id = employee.Id,
                FullName = employee.FullName,
                Email = employee.Email,
                Phone = employee.Phone,
                Role = employee.Role,
                IsActive = employee.IsActive
            };

            return View(model);
        }

        // POST: /Employees/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EmployeeViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }

            employee.FullName = model.FullName;
            employee.Phone = model.Phone;
            employee.Role = model.Role;
            employee.IsActive = model.IsActive;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Данные сотрудника {employee.FullName} обновлены";
            return RedirectToAction("Index");
        }

        // GET: /Employees/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // POST: /Employees/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Сотрудник {employee.FullName} удален";
            }

            return RedirectToAction("Index");
        }
    }
}