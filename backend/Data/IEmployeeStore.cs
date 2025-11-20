using EmployeeManagement.Api.Models;

namespace EmployeeManagement.Api.Data
{
    public interface IEmployeeStore
    {
        Task<(IEnumerable<Employee> Items, int Total)> GetAllAsync(string? search, string? department, int page, int pageSize);
        Task<Employee?> GetByIdAsync(int id);
        Task<Employee> CreateAsync(Employee employee);
        Task<bool> UpdateAsync(int id, Employee employee);
        Task<bool> DeleteAsync(int id);
    }
}
