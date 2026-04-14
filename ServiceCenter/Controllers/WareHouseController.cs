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
    [Authorize(Roles = "Admin,Warehouse")]
    public class WarehouseController : Controller
    {
        private readonly ServiceCenterDbContext _context;

        public WarehouseController(ServiceCenterDbContext context)
        {
            _context = context;
        }

        // GET: /Warehouse/Index
        public async Task<IActionResult> Index()
        {
            var spareParts = await _context.SpareParts
                .OrderBy(s => s.Name)
                .Select(s => new SparePartViewModel
                {
                    Id = s.Id,
                    Article = s.Article,
                    Name = s.Name,
                    Category = s.Category,
                    Quantity = s.Quantity,
                    MinQuantity = s.MinQuantity,
                    PurchasePrice = s.PurchasePrice,
                    SellingPrice = s.SellingPrice,
                    Location = s.Location,
                    Supplier = s.Supplier,
                    Description = s.Description
                })
                .ToListAsync();

            return View(spareParts);
        }

        // GET: /Warehouse/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new SparePartViewModel());
        }

        // POST: /Warehouse/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SparePartViewModel model)
        {
            // Отладка - смотрим, что пришло
            System.Diagnostics.Debug.WriteLine("=== CREATE METHOD CALLED ===");
            System.Diagnostics.Debug.WriteLine($"Article: '{model.Article}'");
            System.Diagnostics.Debug.WriteLine($"Name: '{model.Name}'");
            System.Diagnostics.Debug.WriteLine($"Category: '{model.Category}'");
            System.Diagnostics.Debug.WriteLine($"Quantity: {model.Quantity}");
            System.Diagnostics.Debug.WriteLine($"ModelState.IsValid: {ModelState.IsValid}");

            if (!ModelState.IsValid)
            {
                // Выводим ошибки валидации
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    System.Diagnostics.Debug.WriteLine($"Validation Error: {error.ErrorMessage}");
                }
                return View(model);
            }

            try
            {
                var sparePart = new SparePart
                {
                    Article = model.Article,
                    Name = model.Name,
                    Category = model.Category,
                    Quantity = model.Quantity,
                    MinQuantity = model.MinQuantity == 0 ? 5 : model.MinQuantity,
                    PurchasePrice = model.PurchasePrice,
                    SellingPrice = model.SellingPrice,
                    Location = model.Location ?? "",
                    Supplier = model.Supplier ?? "",
                    Description = model.Description ?? "",
                    CreatedAt = DateTime.Now
                };

                _context.SpareParts.Add(sparePart);
                await _context.SaveChangesAsync();

                System.Diagnostics.Debug.WriteLine($"Saved! ID: {sparePart.Id}");
                TempData["SuccessMessage"] = $"Запчасть {sparePart.Name} добавлена!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR: {ex.Message}");
                TempData["ErrorMessage"] = $"Ошибка: {ex.Message}";
                return View(model);
            }
        }
        // GET: /Warehouse/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var sparePart = await _context.SpareParts.FindAsync(id);
            if (sparePart == null)
            {
                return NotFound();
            }

            var model = new SparePartViewModel
            {
                Id = sparePart.Id,
                Article = sparePart.Article,
                Name = sparePart.Name,
                Category = sparePart.Category,
                Quantity = sparePart.Quantity,
                MinQuantity = sparePart.MinQuantity,
                PurchasePrice = sparePart.PurchasePrice,
                SellingPrice = sparePart.SellingPrice,
                Location = sparePart.Location,
                Supplier = sparePart.Supplier,
                Description = sparePart.Description
            };

            return View(model);
        }

        // POST: /Warehouse/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var sparePart = await _context.SpareParts.FindAsync(id);
            if (sparePart != null)
            {
                _context.SpareParts.Remove(sparePart);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Запчасть {sparePart.Name} удалена";
            }

            return RedirectToAction("Index");
        }
    }
}