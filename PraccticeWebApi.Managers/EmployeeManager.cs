using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PracticeWebApi.DataAccess.Entities;
using PracticeWebApi.Interfaces.IManagers;
using PracticeWebApi.Interfaces.IRepositories;
using PracticeWebApi.Models.DTOs;
using Dto = PracticeWebApi.Models.DTOs;
using Entity = PracticeWebApi.DataAccess.Entities;
using BCrypt.Net;
namespace PracticeWebApi.Managers
{
    public class EmployeeManager : IEmployeeManager
    {

        private readonly IBaseRepository<Entity.Employee> _repo;
        private readonly IMapper _mapper;
        public EmployeeManager(IBaseRepository<Entity.Employee> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        //public async Task<IList<Dto.EmployeeFilterRequest>> GetEmployeesByFilter(Dto.EmployeeFilterRequest filter)
        //{
        //    var employees = await _repo.GetAllAsync();
        //    var queries = employees.AsQueryable();
        //    if (filter.DepartmentId.HasValue)
        //        queries = queries.Where(e => e.DepartmentId == filter.DepartmentId);

        //    if (filter.MinSalary.HasValue)
        //        queries = queries.Where(e => e.Salary >= filter.MinSalary);

        //    if (filter.MaxSalary.HasValue)
        //        queries = queries.Where(e => e.Salary <= filter.MaxSalary);

        //    if (filter.IsActive.HasValue)
        //        queries = queries.Where(e => e.IsActive == filter.IsActive);

        //    if (!string.IsNullOrEmpty(filter.Search))
        //        queries = queries.Where(e => e.FirstName.ToLower().Contains(filter.Search) || e.LastName.Contains(filter.Search));


        //    return _mapper.Map<IList<Dto.EmployeeFilterRequest>>(queries);
        //}

        public async Task<IList<Dto.EmployeeWithDepartmentDto>> GetEmployeesByFilter(Dto.EmployeeFilterRequest filter)
        {
            var employees = await _repo.GetAllAsync();
            var queries = employees.AsQueryable();

            if (filter.DepartmentId.HasValue)
                queries = queries.Where(e => e.DepartmentId == filter.DepartmentId);

            if (filter.MinSalary.HasValue)
                queries = queries.Where(e => e.Salary >= filter.MinSalary);

            if (filter.MaxSalary.HasValue)
                queries = queries.Where(e => e.Salary <= filter.MaxSalary);

            if (filter.IsActive.HasValue)
                queries = queries.Where(e => e.IsActive == filter.IsActive);

            if (!string.IsNullOrEmpty(filter.Search))
                queries = queries.Where(e => e.FirstName.ToLower().Contains(filter.Search.ToLower()) ||
                                             e.LastName.ToLower().Contains(filter.Search.ToLower()));

            return _mapper.Map<IList<Dto.EmployeeWithDepartmentDto>>(queries.ToList());
        }


        public async Task<Dto.AuthenticationResponseDto> ValidateUserAsync(string email, string password)
        {
            var employees = await _repo.GetAllAsync();
            var employee = employees.FirstOrDefault(x => x.Email == email && x.IsActive==true);

            if (employee == null)
                return null;

            // Verify hashed password
            if (!BCrypt.Net.BCrypt.Verify(password, employee.PasswordHash))
                return null;

            return _mapper.Map<Dto.AuthenticationResponseDto>(employee);
        }


        public async Task<bool> RegisterAsync(Dto.RegisterDto registerDto)
        {
            var employees = await _repo.GetAllAsync();
            var existingEmployee = employees.FirstOrDefault(x => x.Email == registerDto.Email);

            if (existingEmployee != null)
                return false; 

            var newEmployee = _mapper.Map<Employee>(registerDto);
            newEmployee.PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);
            newEmployee.IsActive = true;
            newEmployee.CreatedOn = DateTime.UtcNow;

            await _repo.AddAsync(newEmployee);
            return true;
        }

        public async Task<IList<Dto.EmployeeWithDepartmentDto>> GetAllAsync()
        {
            var Employees = await _repo.GetAllAsync();

            return _mapper.Map<IList<Dto.EmployeeWithDepartmentDto>>(Employees);
        }
        public async Task<Dto.EmployeeWithDepartmentDto> GetByIdAsync(int id)
        {
            var Employee = await _repo.GetByIdAsync(id);
            return _mapper.Map<Dto.EmployeeWithDepartmentDto>(Employee);
        }
        public async Task<Dto.EmployeeWithDepartmentDto> AddAsync(Dto.EmployeeCreateDto Employee)
        {
            var newemp = _mapper.Map<Entity.Employee>(Employee);

            await _repo.AddAsync(newemp);
            var response = _mapper.Map<Dto.EmployeeWithDepartmentDto>(newemp);
            return response;
        }

        public async Task PatchAsync(int id, EmployeePatchDto patchDto)
        {
            var employee = await _repo.GetByIdAsync(id);
            if (employee == null) throw new KeyNotFoundException("Employee not found");

            _mapper.Map(patchDto, employee);
            await _repo.UpdateAsync(employee);

        }

        public async Task<Dto.EmployeeWithDepartmentDto> UpdateAsync(Dto.EmployeeUpdateDto Employee)
        {
            var exist = await _repo.GetByIdAsync(Employee.EmployeeId);
            if (exist == null) throw new Exception("invalid");
            _mapper.Map(Employee, exist);

            await _repo.UpdateAsync(exist);
            return _mapper.Map<EmployeeWithDepartmentDto>(exist);
        }
        public async Task DeleteAsync(int id)
        {
            var emp = await _repo.GetByIdAsync(id);
            if (emp == null) throw new KeyNotFoundException("Employee not found");
            emp.IsActive = false;
            await _repo.UpdateAsync(emp);
        }

    }
}
