using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dto = PracticeWebApi.Models.DTOs;
namespace PracticeWebApi.Interfaces.IServices
{

    public interface IEmployeeService
    {
        
        Task<IList<Dto.EmployeeWithDepartmentDto>> GetEmployeesByFilter(Dto.EmployeeFilterRequest Filter);

        Task<IList<Dto.EmployeeWithDepartmentDto>> GetAllAsync();
        Task<Dto.EmployeeWithDepartmentDto> GetByIdAsync(int id);
        Task<Dto.EmployeeWithDepartmentDto> AddAsync(Dto.EmployeeCreateDto employee);
        Task<Dto.EmployeeWithDepartmentDto> UpdateAsync(Dto.EmployeeUpdateDto employee);
        Task PatchAsync(int id, Dto.EmployeePatchDto patchDoc);
        Task DeleteAsync(int id);
    }
}