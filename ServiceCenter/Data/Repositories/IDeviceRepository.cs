using ServiceCenter.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceCenter.Data.Repositories
{
    public interface IDeviceRepository : IRepository<Device>
    {
        Task<IEnumerable<Device>> GetDevicesByClientAsync(int clientId);
        Task<Device> GetDeviceWithHistoryAsync(int id);
        Task<IEnumerable<Device>> SearchDevicesAsync(string searchTerm);
        Task<bool> IsSerialNumberUniqueAsync(string serialNumber, int? excludeId = null);
    }
}