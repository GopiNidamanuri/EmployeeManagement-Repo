using EmployeeManagement.Model;
using EmployeeManagement.Repository;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeController(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        [HttpGet]
        public async Task<IActionResult>GetByAshok()
        {
            var employee = await _employeeRepository.GetAllAsync();

            if (employee != null && employee.Count == 0)
            {
                return NotFound();
            }
            return Ok(employee);
        }

        [HttpGet]
        public async Task<IActionResult>GetAllAsync()
        {
            var employee = await _employeeRepository.GetAllAsync();

            if (employee != null && employee.Count == 0)
            {
                return NotFound();
            }
            return Ok (employee);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);

            if (employee == null)
            {
                return NotFound();
            }
            return Ok (employee);
        }

        [HttpPost]
        public async Task<IActionResult> AddAsync([FromBody] EmployeeCreateRequest employeeRequest)
        {
            if (employeeRequest == null)
            {
                return BadRequest("Employee data is required");
            }

            var isEmployeeExist = await _employeeRepository.IsEmployeeExistAsync(employeeRequest.Email);

            if (isEmployeeExist)
            {
                return Conflict("Employee is already exists");
            }
            var employee = await _employeeRepository.AddAsync(employeeRequest);

            return Ok(employee);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync([FromBody] EmployeeUpdateRequest employeeRequest, [FromRoute] int id)
        {
            //var IsEmployeeExist = await _employeeRepository.IsEmployeeExistAsync(employeeRequest.Email);

            //if (IsEmployeeExist  == false)
            //{
            //    return BadRequest("Employee is not Exist");
            //}

            var existingEmployee = await _employeeRepository.GetExistingEmployeeAsync(id);
            if (existingEmployee == null)
            {
                return BadRequest("Employee is not exist to delete");
            }

            await _employeeRepository.UpdateAsync(10, employeeRequest);
            return Ok("Employee updated successfully");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync([FromRoute]int id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);
            if (employee == null)
            {
                return BadRequest("Employee is not exist to delete");
            }
            await _employeeRepository.DeleteAsync(id);
            return Ok("Employee deleted successfully");


            //int test1 = 10;
            //int test2 = 20;
            //Addition(test1, test2);

            //string test3 = "";
            //string test4 = "";
            //Addition(test3, test4);
        }

        public void Addition(int number1, int number2)
        {

        }
    }
}
