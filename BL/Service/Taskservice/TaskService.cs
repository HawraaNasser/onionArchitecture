using BL.Dto;
using BL.Repository;
using DAL.Data;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace BL.Service.Taskservice
{
    public class TaskService : IRepository<TaskDto>
    {
        private readonly ApplicationDbContext _context;

        public TaskService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<TaskDto> GetAll()
        {
            return _context.Tasks
                .Include(t => t.EmployeeTasks)
                    .ThenInclude(et => et.Employee)
                .Select(t => new TaskDto(t))
                .ToList();
        }

        public TaskDto GetById(int id)
        {
            var task = _context.Tasks
                .Include(t => t.EmployeeTasks)
                    .ThenInclude(et => et.Employee)
                .FirstOrDefault(t => t.Id == id);

            return task != null ? new TaskDto(task) : new TaskDto();
        }

        public TaskDto Add(TaskDto dto)
        {
            if (!string.IsNullOrEmpty(dto.Name))
            {
                var task = dto.ConvertToModel(dto);
                _context.Tasks.Add(task);
                _context.SaveChanges();

                if (dto.EmployeeIds.Any())
                {
                    var validIds = _context.Employees
                        .Where(e => dto.EmployeeIds.Contains(e.Id))
                        .Select(e => e.Id)
                        .ToList();

                    foreach (var empId in validIds)
                    {
                        _context.EmployeeTasks.Add(new EmployeeTask
                        {
                            EmployeeId = empId,
                            TaskId = task.Id
                        });
                    }

                    _context.SaveChanges();
                }

                return new TaskDto(task);
            }

            return new TaskDto();
        }

        public TaskDto Update(TaskDto dto)
        {
            var oldTask = _context.Tasks.FirstOrDefault(t => t.Id == dto.Id);
            if (oldTask != null)
            {
                oldTask.Name = dto.Name;
                oldTask.Date = dto.Date;
                _context.Tasks.Update(oldTask);
                _context.SaveChanges();

                var oldLinks = _context.EmployeeTasks.Where(et => et.TaskId == dto.Id);
                if (oldLinks.Any())
                {
                    _context.EmployeeTasks.RemoveRange(oldLinks);
                    _context.SaveChanges();
                }

                var validEmpIds = _context.Employees
                    .Where(e => dto.EmployeeIds.Contains(e.Id))
                    .Select(e => e.Id)
                    .ToList();

                foreach (var empId in validEmpIds)
                {
                    _context.EmployeeTasks.Add(new EmployeeTask
                    {
                        EmployeeId = empId,
                        TaskId = dto.Id
                    });
                }

                _context.SaveChanges();

                return new TaskDto(oldTask);
            }

            return new TaskDto();
        }

        public bool Delete(int id)
        {
            var task = _context.Tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                _context.Tasks.Remove(task);
                _context.SaveChanges();
                return true;
            }

            return false;
        }
    }
}
