using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PracticeWebApi.Interfaces.IManagers;
using PracticeWebApi.Interfaces.IServices;
using Dto = PracticeWebApi.Models.DTOs;

namespace PracticeWebApi.Services
{
    public class DepartmentService : IDepartmentService
    {

        private readonly IDepartmentManager _manager;
        public DepartmentService(IDepartmentManager manager)
        {
            _manager = manager;
        }
        public async Task<IList<Dto.DepartmentResponseDto>> GetAllAsync() => await _manager.GetAllAsync();
        public async Task<Dto.DepartmentResponseDto> GetByIdAsync(int id) => await _manager.GetByIdAsync(id);
        public async Task<Dto.DepartmentResponseDto> AddAsync(Dto.DepartmentCreateDto Department) => await _manager.AddAsync(Department);
        public async Task<Dto.DepartmentResponseDto> UpdateAsync(Dto.DepartmentUpdateDto Department) => await _manager.UpdateAsync(Department);

        public async Task DeleteAsync(int id) => await _manager.DeleteAsync(id);
    }
}
