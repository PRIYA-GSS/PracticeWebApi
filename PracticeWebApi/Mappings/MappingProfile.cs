using AutoMapper;
using BCrypt.Net;
using PracticeWebApi.DataAccess.Entities;
using PracticeWebApi.Models.DTOs;
using Dto = PracticeWebApi.Models.DTOs;
using Entity = PracticeWebApi.DataAccess.Entities;
namespace PracticeWebApi.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //DepartmentMappings

            CreateMap<Dto.DepartmentCreateDto, Entity.Department>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.DeptName))
                .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.DeptCode));
            CreateMap<Entity.Department, Dto.DepartmentResponseDto>()
               .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.DepartmentId))
               .ForMember(dest => dest.DeptName, opt => opt.MapFrom(src => src.Name))
               .ForMember(dest => dest.DeptCode, opt => opt.MapFrom(src => src.Code));



            //Employee mappings
            CreateMap<Dto.EmployeeCreateDto, Entity.Employee>()
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FName))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.OfficialEmail))
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.PasswordHash = BCrypt.Net.BCrypt.HashPassword(src.Password);
                });

            CreateMap<Dto.EmployeeUpdateDto, Entity.Employee>()
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FName))
                .ForMember(dest=>dest.LastName, opt=>opt.MapFrom(src=>src.LName));

            CreateMap<Dto.EmployeePatchDto, Entity.Employee>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null||srcMember is int || srcMember is string));

            CreateMap<Entity.Employee, Dto.EmployeeWithDepartmentDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FirstName + src.LastName))
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.Name))
                .ForMember(dest => dest.DepartmentCode, opt => opt.MapFrom(src => src.Department.Code));

            CreateMap<Entity.Employee, Dto.EmployeeWithDepartmentDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FirstName + src.LastName))
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.Name))
                .ForMember(dest => dest.DepartmentCode, opt => opt.MapFrom(src => src.Department.Code));

            //Authentication mappings
            CreateMap<Dto.RegisterDto, Entity.Employee>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.PasswordHash = BCrypt.Net.BCrypt.HashPassword(src.Password);
                });
            CreateMap<Dto.LoginDto, Entity.Employee>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore());


            CreateMap<Entity.Employee, Dto.AuthenticationResponseDto>()
                        .ForMember(dest => dest.EmployeeId, opt => opt.MapFrom(src => src.EmployeeId))
                        .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                        .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FirstName + " " + src.LastName));





        }
    }
}
