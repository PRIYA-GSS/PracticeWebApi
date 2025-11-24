using PracticeWebApi.Interfaces.IManagers;
using PracticeWebApi.Interfaces.IServices;
using Dto = PracticeWebApi.Models.DTOs;
namespace PracticeWebApi.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeManager _manager;
        public EmployeeService(IEmployeeManager manager)
        {
            _manager = manager;
        }
       

        public async Task<IList<Dto.EmployeeWithDepartmentDto>> GetEmployeesByFilter(Dto.EmployeeFilterRequest Filter) =>await _manager.GetEmployeesByFilter(Filter);

        public async Task<IList<Dto.EmployeeWithDepartmentDto>> GetAllAsync() => await _manager.GetAllAsync();
        public async Task<Dto.EmployeeWithDepartmentDto> GetByIdAsync(int id) => await _manager.GetByIdAsync(id);
        public async Task<Dto.EmployeeWithDepartmentDto> AddAsync(Dto.EmployeeCreateDto employee) => await _manager.AddAsync(employee);
        public async Task<Dto.EmployeeWithDepartmentDto> UpdateAsync(Dto.EmployeeUpdateDto employee) => await _manager.UpdateAsync(employee);
        public async Task PatchAsync(int id, Dto.EmployeePatchDto patchDoc) => await _manager.PatchAsync(id, patchDoc);
        public async Task DeleteAsync(int id) => await _manager.DeleteAsync(id);
    }
}
