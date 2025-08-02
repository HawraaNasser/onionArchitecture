using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Dto
{
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string SSN { get; set; }
        public int DepartmentId { get; set; }
        public List<int>? TaskIds { get; set; }

        public ICollection<DAL.Models.EmployeeTask>? EmployeeTasks { get; set; }
        public EmployeeDto() { }
        public EmployeeDto(Employee employee)
        {
            Id = employee.Id;
            Name = employee.Name;
            SSN = employee.SSN;
            DepartmentId = employee.DepartmentId;
            TaskIds= employee.EmployeeTasks?.Select(t => t.TaskId).ToList() ?? new List<int>();


        }
        public Employee ConvertToModel(EmployeeDto dto)
        {
            var employee = new Employee()
            {
                Id = dto.Id,
                Name = dto.Name,
                SSN = dto.SSN,
                DepartmentId = dto.DepartmentId,
            };
            return employee;
        }
        public static EmployeeDto FromModel(Employee employee)
        {
            return new EmployeeDto()
            {
                Id = employee.Id,
                Name = employee.Name,
                SSN = employee.SSN,
                DepartmentId= employee.DepartmentId,
            };
        }

    }
}
