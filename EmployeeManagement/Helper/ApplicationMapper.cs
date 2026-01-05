using AutoMapper;
using EmployeeManagement.Data;
using EmployeeManagement.Model;

namespace EmployeeManagement.Helper
{
    public class ApplicationMapper : Profile
    {
        public ApplicationMapper()
        {
            CreateMap<Employee, EmployeeCreateRequest>().ReverseMap();
        }
    }
}
