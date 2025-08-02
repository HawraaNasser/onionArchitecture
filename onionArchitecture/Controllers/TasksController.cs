using BL.Dto;
using BL.Repository;
using BL.Service.EmployeeService;
using BL.Service.Taskservice;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OnioneArch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly IRepository<TaskDto> _taskService;
        public TasksController(IRepository<TaskDto> taskService)
        {
            _taskService = taskService;
        }
        [HttpGet]
        [Route("GetAll")]
        public IActionResult GetAll()
        {

            return Ok(_taskService.GetAll());
        }

        [HttpGet]
        [Route("GetById")]
        public IActionResult GetById(int id)
        {

            return Ok(_taskService.GetById(id));
        }
        [HttpPost]
        [Route(nameof(Add))]
        public IActionResult Add([FromQuery] TaskDto model)
        {
            return Ok(_taskService.Add(model));
        }
        [HttpPut]
        [Route(nameof(Update))]
        public IActionResult Update([FromQuery] TaskDto model)
        {
            return Ok(_taskService.Update(model));

        }
        [HttpDelete]
        [Route(nameof(Delete))]
        public IActionResult Delete([FromQuery] int id)
        {
            return Ok(_taskService.Delete(id));
        }

    }
}
