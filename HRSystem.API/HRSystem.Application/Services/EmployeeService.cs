using AutoMapper;
using HRSystem.Application.Common.Models;
using HRSystem.Application.DTOs.Employee;
using HRSystem.Application.Interfaces;
using HRSystem.Application.Interfaces.Repositories;
using HRSystem.Domain.Entities;

namespace HRSystem.Application.Services
{
    public class EmployeeService(IGenericRepository<Employee> employeeRepo, IMapper _mapper, IUnitOfWork unitOfWork)
    {
     
        public async Task<ApiResponse<EmployeeResponseDto>> GetById(int id, CancellationToken cancellationToken = default) { 
          var employee= await employeeRepo.GetById(id,cancellationToken);
            if (employee == null) {
                return new ApiResponse<EmployeeResponseDto>()
                {
                    StatusCode=404,
                    Success = false,
                    ErrorMessage= "Employee not found",
                  

                };
            }


          var employeeDTO= _mapper.Map<EmployeeResponseDto>(employee);
            return new ApiResponse<EmployeeResponseDto>()
            { 
                StatusCode = 200,   
                Success = true,
                Data = employeeDTO
            };
          
        }
        public async Task<ApiResponse<List<EmployeeResponseDto>>> GetAll( CancellationToken cancellationToken = default)
        {
            var employees = await employeeRepo.GetAll(cancellationToken);
            var employeesDTO = _mapper.Map<List<EmployeeResponseDto>>(employees);
            return new ApiResponse<List<EmployeeResponseDto>>()
            {
                StatusCode = 200,
                Success = true,
                Data = employeesDTO
            };

        }
        public async Task<ApiResponse<string>> AddNewEmployee(EmployeeRequestDto employeeDTO, CancellationToken cancellationToken)
        {
            var employee = _mapper.Map<Employee>(employeeDTO);
            await employeeRepo.Add(employee,cancellationToken);
           await  unitOfWork.SaveChangesAsync(cancellationToken);
            return new ApiResponse<string>()
            {
                StatusCode = 201,
                Success= true,
                Data="Employee was created"

            };
        }
   
        public async Task<ApiResponse<string>> RemoveEmployee(int employeeId, CancellationToken cancellationToken)
        {
            var entityToRemove = await employeeRepo.GetById(employeeId, cancellationToken);
            if (entityToRemove == null) {
                return new ApiResponse<string>()
                {
                    StatusCode = 404,
                    Success = false,
                    Data = "Employee not found"

                };
            }
           employeeRepo.Delete(entityToRemove);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return new ApiResponse<string>()
            {
                StatusCode = 200,
                Success = true,
                Data = "Employee was deleted"

            };
        }

        public async Task<ApiResponse<string>> UpdateEmployee(EmployeeRequestDto employeeDTO, CancellationToken cancellationToken)
        {
          var employeeToUpdate= await employeeRepo.GetById(employeeDTO.Id, cancellationToken);
            if (employeeToUpdate == null) {
                return new ApiResponse<string>()
                {
                    StatusCode = 404,
                    Success = false,
                    Data = "Employee not found"

                };
            }

            _mapper.Map(employeeDTO, employeeToUpdate);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return new ApiResponse<string>()
            {
                StatusCode = 200,
                Success = true,
                Data = "Employee was Updated"

            };
        }



    }
}
