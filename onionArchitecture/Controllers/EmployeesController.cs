using BL.Dto;
using BL.Repository;
using BL.Service.EmployeeService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OnioneArch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IRepository<EmployeeDto> _employeeService;
        public EmployeesController(IRepository<EmployeeDto> employeeService)
        {
            _employeeService = employeeService;
        }
        [HttpGet]
        [Route("GetAll")]
        public IActionResult GetAll()
        {

            return Ok(_employeeService.GetAll());
        }

        [HttpGet]
        [Route("GetById")]
        public IActionResult GetById(int id)
        {

            return Ok(_employeeService.GetById(id));
        }
        [HttpPost]
        [Route(nameof(Add))]
        public IActionResult Add([FromQuery] EmployeeDto model)
        {
            return Ok(_employeeService.Add(model));
        }
        [HttpPut]
        [Route(nameof(Update))]
        public IActionResult Update([FromQuery] EmployeeDto model)
        {
            return Ok(_employeeService.Update(model));

        }
        [HttpDelete]
        [Route(nameof(Delete))]
        public IActionResult Delete([FromQuery] int id)
        {
            return Ok(_employeeService.Delete(id));
        }

    }
}
