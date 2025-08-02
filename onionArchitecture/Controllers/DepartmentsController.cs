using BL.Dto;
using BL.Repository;
using BL.Service.DepartmentService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace OnioneArch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;
        public DepartmentsController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }
        [HttpGet]
        [Route("GetAll")]
        public IActionResult GetAll()
        {

            return Ok(_departmentService.GetAll());
        }

        [HttpGet]
        [Route("GetById")]
        public IActionResult GetById(int id)
        {

            return Ok(_departmentService.GetById(id));
        }
        [HttpPost]
        [Route(nameof(Add))]
        public IActionResult Add([FromQuery] DepartmentDto model)
        {
            return Ok(_departmentService.Add(model));
        }
        [HttpPut]
        [Route(nameof(Update))]
        public IActionResult Update([FromQuery] DepartmentDto model)
        {
            return Ok(_departmentService.Update(model));

        }
        [HttpPut]
        [Route(nameof(CheckDatabase))]
        public IActionResult CheckDatabase([FromQuery] DepartmentDto model)
        {
            return Ok(_departmentService.CheckDatabase(model));

        }
        [HttpDelete]
        [Route(nameof(Delete))]
        public IActionResult Delete([FromQuery] int id)
        {
            return Ok(_departmentService.Delete(id));
        }


    }
}
