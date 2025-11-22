using AutoMapper;
using PracticeWebApi.Interfaces.IManagers;
using PracticeWebApi.Interfaces.IRepositories;
using PracticeWebApi.Models.DTOs;
using Dto = PracticeWebApi.Models.DTOs;
using Entity = PracticeWebApi.DataAccess.Entities;
namespace PracticeWebApi.Managers
{
    public class DepartmentManager:IDepartmentManager
    {
        private readonly IBaseRepository<Entity.Department> _repo;
        private readonly IMapper _mapper;
        public DepartmentManager(IBaseRepository<Entity.Department> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task<IList<Dto.DepartmentResponseDto>> GetAllAsync()
        {
            var departments = await _repo.GetAllAsync();
            return _mapper.Map<IList<Dto.DepartmentResponseDto>>(departments);
        }
        public async Task<Dto.DepartmentResponseDto> GetByIdAsync(int id)
        {
            var department = await _repo.GetByIdAsync(id);
            return _mapper.Map<Dto.DepartmentResponseDto>(department);
        }
        public async Task<Dto.DepartmentResponseDto> AddAsync(Dto.DepartmentCreateDto department)
        {
            var newdept = _mapper.Map<Entity.Department>(department);
            await _repo.AddAsync(newdept);
            var response = _mapper.Map<Dto.DepartmentResponseDto>(newdept);
            return response;
        }
        public async Task<Dto.DepartmentResponseDto>  UpdateAsync(Dto.DepartmentUpdateDto department)
        {
            var dept = await _repo.GetByIdAsync(department.DepartmentId);
            if (dept == null) throw new Exception("invalid");
            _mapper.Map(department, dept);
            await _repo.UpdateAsync(dept);
            return _mapper.Map<Dto.DepartmentResponseDto>(dept);
        }
        public async Task DeleteAsync(int id)
        {
            await _repo.DeleteAsync(id);
        }
    }
}
