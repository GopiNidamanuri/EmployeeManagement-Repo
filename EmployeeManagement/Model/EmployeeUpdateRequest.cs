using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Model
{
    public class EmployeeUpdateRequest
    {
        public string Name { get; set; }

        [Range(1,10000)]
        public int Salary { get; set; }

        public string Location { get; set; }

        public string Email { get; set; }

        public string Department { get; set; }

        public string Qualification { get; set; }
    }
}
