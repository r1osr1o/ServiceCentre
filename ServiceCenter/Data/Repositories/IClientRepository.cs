using ServiceCenter.Models;
using ServiceCenter.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceCenter.Data.Repositories
{
    public interface IClientRepository : IRepository<Client>
    {
        Task<Client> GetByEmailAsync(string email);
        Task<Client> GetByPhoneAsync(string phone);
        Task<Client> GetClientWithDetailsAsync(int id);
        Task<IEnumerable<Client>> SearchClientsAsync(string searchTerm);
        Task<ClientStatisticsViewModel> GetClientStatisticsAsync();
        Task<bool> IsEmailUniqueAsync(string email, int? excludeId = null);
        Task<bool> IsPhoneUniqueAsync(string phone, int? excludeId = null);
    }
}