using BL.Dto;
using BL.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Service.DepartmentService
{
    public interface IDepartmentService:IRepository<DepartmentDto>
    {
        bool CheckDatabase(DepartmentDto model);
    }
}
