using Microsoft.EntityFrameworkCore;
using ServiceCenter.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceCenter.Data.Repositories
{
    public class DeviceRepository : Repository<Device>, IDeviceRepository
    {
        public DeviceRepository(ServiceCenterDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Device>> GetDevicesByClientAsync(int clientId)
        {
            return await _dbSet
                .Where(d => d.ClientId == clientId)
                .OrderByDescending(d => d.CreatedAt)
                .ToListAsync();
        }

        public async Task<Device> GetDeviceWithHistoryAsync(int id)
        {
            return await _dbSet
                .Include(d => d.Orders)
                    .ThenInclude(o => o.Client)
                .Include(d => d.Client)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<IEnumerable<Device>> SearchDevicesAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllAsync();

            return await _dbSet
                .Where(d => d.Brand.Contains(searchTerm) ||
                           d.Model.Contains(searchTerm) ||
                           (d.SerialNumber != null && d.SerialNumber.Contains(searchTerm)) ||
                           (d.Imei != null && d.Imei.Contains(searchTerm)))
                .Include(d => d.Client)
                .OrderBy(d => d.Brand)
                .ToListAsync();
        }

        public async Task<bool> IsSerialNumberUniqueAsync(string serialNumber, int? excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(serialNumber))
                return true;

            var query = _dbSet.Where(d => d.SerialNumber == serialNumber);
            if (excludeId.HasValue)
            {
                query = query.Where(d => d.Id != excludeId.Value);
            }
            return !await query.AnyAsync();
        }
    }
}