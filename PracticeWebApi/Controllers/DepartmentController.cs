using Microsoft.AspNetCore.Mvc;
using PracticeWebApi.Interfaces.IServices;
using Dto = PracticeWebApi.Models.DTOs;
namespace PracticeWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _service;
        public DepartmentController(IDepartmentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var Departments = await _service.GetAllAsync();
            return Ok(Departments);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {

            var Department = await _service.GetByIdAsync(id);
            return Department == null ? NotFound() : Ok(Department);

        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Dto.DepartmentCreateDto DepartmentDto)
        {

            await _service.AddAsync(DepartmentDto);
            return Ok("Added Successfully");

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Dto.DepartmentUpdateDto DepartmentDto)
        {
            if (id != DepartmentDto.DepartmentId) return BadRequest();
            await _service.UpdateAsync(DepartmentDto);
            return Ok("Updated Successfully");
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)

        {
            await _service.DeleteAsync(id);
            return Ok("DeletedSuccessfully");
        }
    }
}
