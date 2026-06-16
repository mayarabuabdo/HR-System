using AutoMapper;
using HRSystem.Domain.Entities;
using HRSystem.Application.DTOs.Employee;
using HRSystem.Application.DTOs.Department;

namespace HRSystem.Application.Common.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            /*Employee*/
            CreateMap<Employee, EmployeeResponseDto>()
           .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.Name)); 
            CreateMap<EmployeeRequestDto, Employee>();

            /*Department*/
            CreateMap<Department, DepartmentResponseDto>();
            CreateMap<DepartmentRequestDto, Department>();
        }
    }
}