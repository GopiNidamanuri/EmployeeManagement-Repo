using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Model
{
    public class EmployeeCreateRequest
    {
        [Required(ErrorMessage ="Please enter the name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please enter salary")]
        [Range(1,10000)]
        public int Salary { get; set; }

        public string Location { get; set; }

        public string Email { get; set; }

        public string Department { get; set; }

        public string Qualification { get; set; }
    }
}
