using Microsoft.EntityFrameworkCore;
using ServiceCenter.Models;
using ServiceCenter.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceCenter.Data.Repositories
{
    public class SparePartRepository : Repository<SparePart>, ISparePartRepository
    {
        public SparePartRepository(ServiceCenterDbContext context) : base(context)
        {
        }

        public async Task<SparePart> GetByArticleAsync(string article)
        {
            return await _dbSet.FirstOrDefaultAsync(s => s.Article == article);
        }

        public async Task<IEnumerable<SparePart>> GetByCategoryAsync(string category)
        {
            return await _dbSet
                .Where(s => s.Category == category)
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<SparePart>> GetLowStockAsync()
        {
            return await _dbSet
                .Where(s => s.Quantity <= s.MinQuantity && s.Quantity > 0)
                .OrderBy(s => s.Quantity)
                .ToListAsync();
        }

        public async Task<IEnumerable<SparePart>> GetCriticalStockAsync()
        {
            return await _dbSet
                .Where(s => s.Quantity <= 0)
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<SparePart>> SearchSparePartsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllAsync();

            return await _dbSet
                .Where(s => s.Name.Contains(searchTerm) ||
                           s.Article.Contains(searchTerm) ||
                           (s.Category != null && s.Category.Contains(searchTerm)) ||
                           (s.Supplier != null && s.Supplier.Contains(searchTerm)))
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<SparePartStatisticsViewModel> GetSparePartStatisticsAsync()
        {
            var allParts = await _dbSet.ToListAsync();

            return new SparePartStatisticsViewModel
            {
                TotalSpareParts = allParts.Count,
                LowStockCount = allParts.Count(s => s.Quantity <= s.MinQuantity && s.Quantity > 0),
                CriticalStockCount = allParts.Count(s => s.Quantity <= 0),
                TotalValue = allParts.Sum(s => s.Quantity * s.PurchasePrice),
                TotalRetailValue = allParts.Sum(s => s.Quantity * s.SellingPrice),
                ByCategory = allParts
                    .GroupBy(s => s.Category)
                    .Select(static g => new CategoryStockViewModel
                    {
                        Category = g.Key,
                        Count = g.Count(),
                        TotalValue = g.Sum(s => s.Quantity * s.PurchasePrice),
                        LowStockCount = g.Count(s => s.Quantity <= s.MinQuantity)
                    }).ToList()
            };
        }

        public async Task UpdateStockAsync(int sparePartId, int quantity, string operationType, int employeeId, int? orderId = null)
        {
            var sparePart = await GetByIdAsync(sparePartId);
            if (sparePart == null)
                throw new ArgumentException($"Запчасть с ID {sparePartId} не найдена");

            // Обновляем количество
            if (operationType == "Приход")
            {
                sparePart.Quantity += quantity;
            }
            else if (operationType == "Расход" || operationType == "Списание")
            {
                if (sparePart.Quantity < quantity)
                    throw new InvalidOperationException($"Недостаточно запчастей на складе. Доступно: {sparePart.Quantity}");
                sparePart.Quantity -= quantity;
            }

            // Записываем операцию
            var stockOperation = new StockOperation
            {
                SparePartId = sparePartId,
                OperationType = operationType,
                Quantity = quantity,
                EmployeeId = employeeId,
                OrderId = orderId,
                Comment = $"{operationType} {quantity} шт.",
                OperationDate = DateTime.Now
            };

            _context.StockOperations.Add(stockOperation);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<string>> GetAllCategoriesAsync()
        {
            return await _dbSet
                .Select(s => s.Category)
                .Where(c => !string.IsNullOrEmpty(c))
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();
        }
    }
}