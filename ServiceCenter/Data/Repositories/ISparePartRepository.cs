using ServiceCenter.Models;
using ServiceCenter.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceCenter.Data.Repositories
{
    public interface ISparePartRepository : IRepository<SparePart>
    {
        Task<SparePart> GetByArticleAsync(string article);
        Task<IEnumerable<SparePart>> GetByCategoryAsync(string category);
        Task<IEnumerable<SparePart>> GetLowStockAsync();
        Task<IEnumerable<SparePart>> GetCriticalStockAsync();
        Task<IEnumerable<SparePart>> SearchSparePartsAsync(string searchTerm);
        Task<SparePartStatisticsViewModel> GetSparePartStatisticsAsync();
        Task UpdateStockAsync(int sparePartId, int quantity, string operationType, int employeeId, int? orderId = null);
        Task<IEnumerable<string>> GetAllCategoriesAsync();
    }
}