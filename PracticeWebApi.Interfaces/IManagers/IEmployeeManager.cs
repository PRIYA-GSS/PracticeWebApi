using Dto = PracticeWebApi.Models.DTOs;
namespace PracticeWebApi.Interfaces.IManagers
{
    public interface IEmployeeManager
    {
        Task<Dto.AuthenticationResponseDto> ValidateUserAsync(string email, string password);
        Task<bool> RegisterAsync(Dto.RegisterDto registerDto);
        Task<IList<Dto.EmployeeWithDepartmentDto>> GetEmployeesByFilter(Dto.EmployeeFilterRequest Filter);
        Task<IList<Dto.EmployeeWithDepartmentDto>> GetAllAsync();
        Task<Dto.EmployeeWithDepartmentDto> GetByIdAsync(int id);
        Task<Dto.EmployeeWithDepartmentDto> AddAsync(Dto.EmployeeCreateDto employee);
        Task<Dto.EmployeeWithDepartmentDto> UpdateAsync(Dto.EmployeeUpdateDto employee);
        Task PatchAsync(int id, Dto.EmployeePatchDto patchDoc);
        Task DeleteAsync(int id);

    }
}
