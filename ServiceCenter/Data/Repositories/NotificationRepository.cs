using Microsoft.EntityFrameworkCore;
using ServiceCenter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceCenter.Data.Repositories
{
    public class NotificationRepository : Repository<Notification>, INotificationRepository
    {
        public NotificationRepository(ServiceCenterDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Notification>> GetUnreadForClientAsync(int clientId)
        {
            return await _dbSet
                .Where(n => n.ClientId == clientId && !n.IsRead)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Notification>> GetUnreadForEmployeeAsync(int employeeId)
        {
            return await _dbSet
                .Where(n => n.EmployeeId == employeeId && !n.IsRead)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task MarkAsReadAsync(int notificationId)
        {
            var notification = await GetByIdAsync(notificationId);
            if (notification != null && !notification.IsRead)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.Now;
                await _context.SaveChangesAsync();
            }
        }

        public async Task MarkAllAsReadForClientAsync(int clientId)
        {
            var notifications = await _dbSet
                .Where(n => n.ClientId == clientId && !n.IsRead)
                .ToListAsync();

            foreach (var notification in notifications)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.Now;
            }
            await _context.SaveChangesAsync();
        }

        public async Task MarkAllAsReadForEmployeeAsync(int employeeId)
        {
            var notifications = await _dbSet
                .Where(n => n.EmployeeId == employeeId && !n.IsRead)
                .ToListAsync();

            foreach (var notification in notifications)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.Now;
            }
            await _context.SaveChangesAsync();
        }
    }
}