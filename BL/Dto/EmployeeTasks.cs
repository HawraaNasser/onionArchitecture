using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Dto
{
    public class EmployeeTasks
    {
        public int EmployeeId { get; set; }
        public int TaskId { get; set; } 
    

    public EmployeeTasks(DAL.Models.EmployeeTask et)
        {
            this.EmployeeId = et.EmployeeId;
            this.TaskId = et.TaskId;


        }
    public EmployeeTasks()
        {

        }
    }
}
