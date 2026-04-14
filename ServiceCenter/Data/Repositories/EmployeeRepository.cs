using Microsoft.EntityFrameworkCore;
using ServiceCenter.Models;
using ServiceCenter.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceCenter.Data.Repositories
{
    public class EmployeeRepository : Repository<Employee>, IEmployeeRepository
    {
        public EmployeeRepository(ServiceCenterDbContext context) : base(context)
        {
        }

        public async Task<Employee> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(e => e.Email == email);
        }

        public async Task<IEnumerable<Employee>> GetByRoleAsync(string role)
        {
            return await _dbSet.Where(e => e.Role == role && e.IsActive).ToListAsync();
        }

        public async Task<IEnumerable<Employee>> GetActiveEmployeesAsync()
        {
            return await _dbSet.Where(e => e.IsActive).OrderBy(e => e.FullName).ToListAsync();
        }

        public async Task<EmployeeStatisticsViewModel> GetEmployeeStatisticsAsync()
        {
            return new EmployeeStatisticsViewModel
            {
                TotalEmployees = await _dbSet.CountAsync(),
                ActiveEmployees = await _dbSet.CountAsync(e => e.IsActive),
                Admins = await _dbSet.CountAsync(e => e.Role == "Admin"),
                Managers = await _dbSet.CountAsync(e => e.Role == "Manager"),
                Engineers = await _dbSet.CountAsync(e => e.Role == "Engineer"),
                Warehouse = await _dbSet.CountAsync(e => e.Role == "Warehouse"),
                RecentlyActive = await _dbSet.CountAsync(e => e.LastLogin.HasValue && e.LastLogin.Value >= DateTime.Now.AddDays(-7))
            };
        }

        public async Task UpdateLastLoginAsync(int employeeId)
        {
            var employee = await GetByIdAsync(employeeId);
            if (employee != null)
            {
                employee.LastLogin = DateTime.Now;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> IsEmailUniqueAsync(string email, int? excludeId = null)
        {
            var query = _dbSet.Where(e => e.Email == email);
            if (excludeId.HasValue)
            {
                query = query.Where(e => e.Id != excludeId.Value);
            }
            return !await query.AnyAsync();
        }
    }
}