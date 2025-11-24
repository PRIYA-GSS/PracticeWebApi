using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PracticeWebApi.Interfaces.IServices;

using Dto = PracticeWebApi.Models.DTOs;
namespace PracticeWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _service;
        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }



        [Authorize]

        [HttpGet]
        public async Task<IActionResult> GetAll(Dto.EmployeeFilterRequest employee)
        {
            if (employee!=null)
            {
                return Ok(await _service.GetEmployeesByFilter(employee));
            }


            return Ok(await _service.GetAllAsync());
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {

            var Employee = await _service.GetByIdAsync(id);
            return Employee == null ? NotFound() : Ok(Employee);

        }
        [HttpPost]
        public async Task<IActionResult> Create(Dto.EmployeeCreateDto EmployeeDto)
        {

            await _service.AddAsync(EmployeeDto);
            return Ok("Added Successfully");

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Dto.EmployeeUpdateDto EmployeeDto)
        {
            if (id != EmployeeDto.EmployeeId) return BadRequest();
            await _service.UpdateAsync(EmployeeDto);
            return Ok("Updated");
        }
        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchAsync(int id, Dto.EmployeePatchDto patchDoc)
        {
            if (patchDoc == null) return BadRequest();

            await _service.PatchAsync(id, patchDoc);
            return Ok("Updated Successfully");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)

        {
            await _service.DeleteAsync(id);
            return Ok("Deleted Successfully");
        }
    }
}
