using ServiceCenter.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceCenter.Data.Repositories
{
    public interface INotificationRepository : IRepository<Notification>
    {
        Task<IEnumerable<Notification>> GetUnreadForClientAsync(int clientId);
        Task<IEnumerable<Notification>> GetUnreadForEmployeeAsync(int employeeId);
        Task MarkAsReadAsync(int notificationId);
        Task MarkAllAsReadForClientAsync(int clientId);
        Task MarkAllAsReadForEmployeeAsync(int employeeId);
    }
}