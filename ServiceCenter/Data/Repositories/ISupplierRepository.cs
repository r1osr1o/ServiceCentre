using ServiceCenter.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceCenter.Data.Repositories
{
    public interface ISupplierRepository : IRepository<Supplier>
    {
        Task<Supplier> GetByNameAsync(string name);
        Task<IEnumerable<Supplier>> SearchSuppliersAsync(string searchTerm);
        Task<bool> IsPhoneUniqueAsync(string phone, int? excludeId = null);
    }
}