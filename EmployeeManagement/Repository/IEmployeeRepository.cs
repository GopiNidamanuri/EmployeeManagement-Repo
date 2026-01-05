using EmployeeManagement.Data;
using EmployeeManagement.Model;

namespace EmployeeManagement.Repository
{
    public interface IEmployeeRepository
    {
        Task<List<EmployeeCreateRequest>> GetAllAsync();

        Task<EmployeeCreateRequest> GetByIdAsync(int id);

        Task<Employee> AddAsync(EmployeeCreateRequest employeeModel);

        Task UpdateAsync(int id, EmployeeUpdateRequest employeeModel);

        Task DeleteAsync(int id);

        Task<bool> IsEmployeeExistAsync(string  email);

        Task<Employee> GetExistingEmployeeAsync(int id);
    }
}