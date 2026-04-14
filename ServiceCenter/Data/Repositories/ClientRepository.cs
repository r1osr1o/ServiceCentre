using Microsoft.EntityFrameworkCore;
using ServiceCenter.Models;
using ServiceCenter.ViewModels;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceCenter.Data.Repositories
{
    public class ClientRepository : Repository<Client>, IClientRepository
    {
        public ClientRepository(ServiceCenterDbContext context) : base(context)
        {
        }

        public async Task<Client> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(c => c.Email == email);
        }

        public async Task<Client> GetByPhoneAsync(string phone)
        {
            return await _dbSet.FirstOrDefaultAsync(c => c.Phone == phone);
        }

        public async Task<Client> GetClientWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(c => c.Devices)
                .Include(c => c.Orders)
                    .ThenInclude(o => o.Device)
                .Include(c => c.Creator)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Client>> SearchClientsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllAsync();

            return await _dbSet
                .Where(c => c.FullName.Contains(searchTerm) ||
                           c.Phone.Contains(searchTerm) ||
                           (c.Email != null && c.Email.Contains(searchTerm)))
                .OrderBy(c => c.FullName)
                .ToListAsync();
        }

        public async Task<ClientStatisticsViewModel> GetClientStatisticsAsync()
        {
            return new ClientStatisticsViewModel
            {
                TotalClients = await _dbSet.CountAsync(),
                NewThisMonth = await _dbSet.CountAsync(c => c.CreatedAt >= System.DateTime.Now.AddMonths(-1)),
                TotalSpent = await _context.Orders
                    .Where(o => o.Status == "Выдан")
                    .SumAsync(o => o.TotalCost ?? 0),
                AverageOrderValue = await _context.Orders
                    .Where(o => o.Status == "Выдан")
                    .AverageAsync(o => o.TotalCost ?? 0)
            };
        }

        public async Task<bool> IsEmailUniqueAsync(string email, int? excludeId = null)
        {
            var query = _dbSet.Where(c => c.Email == email);
            if (excludeId.HasValue)
            {
                query = query.Where(c => c.Id != excludeId.Value);
            }
            return !await query.AnyAsync();
        }

        public async Task<bool> IsPhoneUniqueAsync(string phone, int? excludeId = null)
        {
            var query = _dbSet.Where(c => c.Phone == phone);
            if (excludeId.HasValue)
            {
                query = query.Where(c => c.Id != excludeId.Value);
            }
            return !await query.AnyAsync();
        }
    }
}