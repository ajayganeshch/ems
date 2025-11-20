using System.Text.Json;
using EmployeeManagement.Api.Models;

namespace EmployeeManagement.Api.Data
{
    /// <summary>
    /// Simple JSON file-backed employee store.
    /// Thread-safe via a private lock. Suitable for local/dev only.
    /// </summary>
    public class EmployeeStore : IEmployeeStore
    {
        private readonly string _filePath;
        private readonly object _lock = new object();
        private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };

        public EmployeeStore(string filePath)
        {
            _filePath = filePath;
            EnsureDataFile();
        }

        private void EnsureDataFile()
        {
            var dir = Path.GetDirectoryName(_filePath) ?? "data";
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

            if (!File.Exists(_filePath))
            {
                // Seed initial data
                var seed = new List<Employee>
                {
                    new Employee { Id = 1, FirstName = "Alice", LastName = "Johnson", Email = "alice.johnson@example.com", Phone = "555-0101", JobTitle = "Software Engineer", Department = "Engineering", DateOfJoining = new DateTime(2020,3,15), Salary = 85000m },
                    new Employee { Id = 2, FirstName = "Bob", LastName = "Kumar", Email = "bob.kumar@example.com", Phone = "555-0202", JobTitle = "Product Manager", Department = "Product", DateOfJoining = new DateTime(2019,7,1), Salary = 95000m },
                    new Employee { Id = 3, FirstName = "Carol", LastName = "Singh", Email = "carol.singh@example.com", Phone = "555-0303", JobTitle = "HR Specialist", Department = "HR", DateOfJoining = new DateTime(2021,11,10), Salary = 60000m }
                };
                WriteAll(seed);
            }
        }

        private List<Employee> ReadAll()
        {
            lock (_lock)
            {
                var text = File.ReadAllText(_filePath);
                if (string.IsNullOrWhiteSpace(text)) return new List<Employee>();
                try
                {
                    var list = JsonSerializer.Deserialize<List<Employee>>(text, _jsonOptions);
                    return list ?? new List<Employee>();
                }
                catch
                {
                    // If the file is corrupted, return empty list to avoid crashes.
                    return new List<Employee>();
                }
            }
        }

        private void WriteAll(List<Employee> items)
        {
            lock (_lock)
            {
                var text = JsonSerializer.Serialize(items, _jsonOptions);
                File.WriteAllText(_filePath, text);
            }
        }

        public Task<(IEnumerable<Employee> Items, int Total)> GetAllAsync(string? search, string? department, int page, int pageSize)
        {
            var items = ReadAll().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLowerInvariant();
                items = items.Where(e => $"{e.FirstName} {e.LastName}".ToLowerInvariant().Contains(s) || (e.Email ?? "").ToLowerInvariant().Contains(s));
            }

            if (!string.IsNullOrWhiteSpace(department))
            {
                var dept = department.Trim().ToLowerInvariant();
                items = items.Where(e => (e.Department ?? "").ToLowerInvariant().Contains(dept));
            }

            var total = items.Count();
            var paged = items.OrderBy(e => e.Id).Skip((page - 1) * pageSize).Take(pageSize).ToList();
            return Task.FromResult(((IEnumerable<Employee>)paged, total));
        }

        public Task<Employee?> GetByIdAsync(int id)
        {
            var emp = ReadAll().FirstOrDefault(e => e.Id == id);
            return Task.FromResult(emp);
        }

        public Task<Employee> CreateAsync(Employee employee)
        {
            var all = ReadAll();

            // assign new id
            var nextId = (all.Count == 0) ? 1 : all.Max(e => e.Id) + 1;
            employee.Id = nextId;

            // ensure email uniqueness
            if (all.Any(e => string.Equals(e.Email, employee.Email, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Email already exists.");

            all.Add(employee);
            WriteAll(all);
            return Task.FromResult(employee);
        }

        public Task<bool> UpdateAsync(int id, Employee employee)
        {
            var all = ReadAll();
            var existing = all.FirstOrDefault(e => e.Id == id);
            if (existing == null) return Task.FromResult(false);

            // email uniqueness check
            if (!string.Equals(existing.Email, employee.Email, StringComparison.OrdinalIgnoreCase)
                && all.Any(e => e.Id != id && string.Equals(e.Email, employee.Email, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("Email already in use by another employee.");
            }

            existing.FirstName = employee.FirstName;
            existing.LastName = employee.LastName;
            existing.Email = employee.Email;
            existing.Phone = employee.Phone;
            existing.JobTitle = employee.JobTitle;
            existing.Department = employee.Department;
            existing.DateOfJoining = employee.DateOfJoining;
            existing.Salary = employee.Salary;

            WriteAll(all);
            return Task.FromResult(true);
        }

        public Task<bool> DeleteAsync(int id)
        {
            var all = ReadAll();
            var existing = all.FirstOrDefault(e => e.Id == id);
            if (existing == null) return Task.FromResult(false);
            all.Remove(existing);
            WriteAll(all);
            return Task.FromResult(true);
        }
    }
}
