using BL.Dto;
using BL.Repository;
using DAL.Data;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace BL.Service.EmployeeService
{
    public class EmployeeService : IRepository<EmployeeDto>
    {
        private readonly ApplicationDbContext _context;

        public EmployeeService(ApplicationDbContext context)
        {
            _context = context;
        }

        public EmployeeDto Add(EmployeeDto dto)
        {
            if (!string.IsNullOrEmpty(dto.Name))
            {
                var employee = dto.ConvertToModel(dto);
                _context.Employees.Add(employee);
                _context.SaveChanges();

                if (dto.TaskIds.Any())
                {
                    var validIds = _context.Tasks
                        .Where(t => dto.TaskIds.Contains(t.Id))
                        .Select(t => t.Id)
                        .ToList();

                    foreach (var taskId in validIds)
                    {
                        _context.EmployeeTasks.Add(new EmployeeTask
                        {
                            EmployeeId = employee.Id,
                            TaskId = taskId
                        });
                    }

                    _context.SaveChanges();
                }

                return new EmployeeDto(employee);
            }

            return new EmployeeDto();
        }

        public bool Delete(int id)
        {
            var employee = _context.Employees.FirstOrDefault(e => e.Id == id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                _context.SaveChanges();
                return true;
            }
            return false;
        }

        public List<EmployeeDto> GetAll()
        {
            return _context.Employees
                .Include(e => e.EmployeeTasks)
                    .ThenInclude(et => et.Task)
                .Select(e => new EmployeeDto(e))
                .ToList();
        }

        public EmployeeDto GetById(int id)
        {
            var employee = _context.Employees
               .Include(e => e.EmployeeTasks)
                   .ThenInclude(et => et.Task)
               .FirstOrDefault(e => e.Id == id);

            return employee != null ? new EmployeeDto(employee) : new EmployeeDto();
        }

        public EmployeeDto Update(EmployeeDto dto)
        {
            var oldEmployee = _context.Employees.FirstOrDefault(e => e.Id == dto.Id);
            if (oldEmployee != null)
            {
                oldEmployee.Name = dto.Name;
                oldEmployee.SSN = dto.SSN;
                oldEmployee.DepartmentId = dto.DepartmentId;

                _context.Employees.Update(oldEmployee);
                _context.SaveChanges();

                var oldTasks = _context.EmployeeTasks.Where(et => et.EmployeeId == dto.Id);
                if (oldTasks.Any())
                {
                    _context.EmployeeTasks.RemoveRange(oldTasks);
                    _context.SaveChanges();
                }

                var validTaskIds = _context.Tasks
                    .Where(t => dto.TaskIds.Contains(t.Id))
                    .Select(t => t.Id)
                    .ToList();

                foreach (var taskId in validTaskIds)
                {
                    _context.EmployeeTasks.Add(new EmployeeTask
                    {
                        EmployeeId = dto.Id,
                        TaskId = taskId
                    });
                }

                _context.SaveChanges();

                return new EmployeeDto(oldEmployee);
            }

            return new EmployeeDto();
        }
    }

}