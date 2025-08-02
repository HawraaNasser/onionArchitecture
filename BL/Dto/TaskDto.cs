using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task = DAL.Models.Task;

namespace BL.Dto
{
    public class TaskDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public List<int>? EmployeeIds { get; set; }
        public TaskDto() { }
        public TaskDto(Task task)
        {
            Id = task.Id;
            Name = task.Name;
            Date = task.Date;
            EmployeeIds = task.EmployeeTasks?.Select(t => t.EmployeeId).ToList();
        }
        public Task ConvertToModel(TaskDto dto)
        {
            var task = new Task()
            {
                Id = dto.Id,
                Name = dto.Name,
                Date = dto.Date
            };
            return task;
        }
        public static TaskDto FromModel(Task Task)
        {
            return new TaskDto()
            {
                Id = Task.Id,
                Name = Task.Name,
                Date=Task.Date
            };
        }

    }
}
