using ServiceCenter.Models;
using ServiceCenter.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceCenter.Data.Repositories
{
    public interface IEmployeeRepository : IRepository<Employee>
    {
        Task<Employee> GetByEmailAsync(string email);
        Task<IEnumerable<Employee>> GetByRoleAsync(string role);
        Task<IEnumerable<Employee>> GetActiveEmployeesAsync();
        Task<EmployeeStatisticsViewModel> GetEmployeeStatisticsAsync();
        Task UpdateLastLoginAsync(int employeeId);
        Task<bool> IsEmailUniqueAsync(string email, int? excludeId = null);
    }
}