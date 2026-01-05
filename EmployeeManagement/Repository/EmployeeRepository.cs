using AutoMapper;
using EmployeeManagement.Data;
using EmployeeManagement.Model;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly EmployeeDbContext _context;
        private readonly IMapper _mapper;

        public EmployeeRepository(EmployeeDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<EmployeeCreateRequest>> GetAllAsync()
        {
            var employee = await _context.Employees.ToListAsync();

            return _mapper.Map<List<EmployeeCreateRequest>>(employee);
        }

        public async Task<EmployeeCreateRequest> GetByIdAsync(int id)
        {
            var employee = await _context.Employees.FirstOrDefaultAsync(x => x.Id == id);

            return _mapper.Map<EmployeeCreateRequest>(employee);
        }

        public async Task<Employee> AddAsync(EmployeeCreateRequest employeeModel)
        {
            var employee = _mapper.Map<Employee>(employeeModel);

            await _context.Employees.AddAsync(employee);

            await _context.SaveChangesAsync();

            return employee;
        }

        public async Task UpdateAsync(int id, EmployeeUpdateRequest employeeModel)
        {
            var existingEmployee = await _context.Employees.FirstOrDefaultAsync(x => x.Id == id);
          
            _mapper.Map(employeeModel, existingEmployee);

            existingEmployee.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var existingEmployee = await _context.Employees.FirstOrDefaultAsync(x => x.Id == id);

            _context.Employees.Remove(existingEmployee);

            await _context.SaveChangesAsync();
        }

        public async Task<bool> IsEmployeeExistAsync(string email)
        {
            var employee = await _context.Employees.AnyAsync(x => x.Email == email);

            return employee;
        }

        public async Task<Employee> GetExistingEmployeeAsync(int id)
        {
            var employee = await _context.Employees.FirstOrDefaultAsync(x => x.Id == id);

            return employee;
        }
    }
}

