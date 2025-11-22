using Dto = PracticeWebApi.Models.DTOs;
namespace PracticeWebApi.Interfaces.IManagers
{
    public interface IDepartmentManager
    {
        Task<IList<Dto.DepartmentResponseDto>> GetAllAsync();
        Task<Dto.DepartmentResponseDto> GetByIdAsync(int id);
        Task<Dto.DepartmentResponseDto> AddAsync(Dto.DepartmentCreateDto department);
        Task<Dto.DepartmentResponseDto> UpdateAsync(Dto.DepartmentUpdateDto department);
        Task DeleteAsync(int id);
    }
}
