using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Dto
{
    public class DepartmentDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }

        public DepartmentDto() { }
        public DepartmentDto(Department department) 
        {

            Id = department.Id;
            Name = department.Name;
            Description = department.Description;
            

        }

        public Department ConvertToModel(DepartmentDto dto)
        {
            var department = new Department()
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description
            };
            return department;
        }
        public static DepartmentDto FromModel(DepartmentDto department)
        {
            return new DepartmentDto()
            {
                Id = department.Id,
                Name = department.Name,
                Description = department.Description
            };
        }
    }
}
