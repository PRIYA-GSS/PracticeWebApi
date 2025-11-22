using Dto = PracticeWebApi.Models.DTOs;
namespace PracticeWebApi.Interfaces.IServices
{
    public interface IDepartmentService
    {
        Task<IList<Dto.DepartmentResponseDto>> GetAllAsync();
        Task<Dto.DepartmentResponseDto> GetByIdAsync(int id);
        Task<Dto.DepartmentResponseDto> AddAsync(Dto.DepartmentCreateDto department);
        Task<Dto.DepartmentResponseDto> UpdateAsync(Dto.DepartmentUpdateDto department);
        Task DeleteAsync(int id);
    }
}
