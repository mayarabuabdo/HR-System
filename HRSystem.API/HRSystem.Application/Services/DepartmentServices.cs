using AutoMapper;
using HRSystem.Application.Common.Models;
using HRSystem.Application.DTOs.Department;
using HRSystem.Application.DTOs.Employee;
using HRSystem.Application.Interfaces;
using HRSystem.Application.Interfaces.IServices;
using HRSystem.Application.Interfaces.Repositories;
using HRSystem.Application.Specifications;
using HRSystem.Domain.Entities;

namespace HRSystem.Application.Services
{
    public class DepartmentServices(IGenericRepository<Department> departmentRepo, IMapper _mapper, IUnitOfWork unitOfWork) : IDepartmentServices
    {
        public async Task<ApiResponse<List<DepartmentResponseDto>>> GetBySpecification(DepartmentQueries query, CancellationToken cancellationToken = default)
        {
            var spec = new DepartmentSpecification(query);

            var departments = await departmentRepo.GetBySpecification(spec);
            var departmentsDTO = _mapper.Map<List<DepartmentResponseDto>>(departments);
            return new ApiResponse<List<DepartmentResponseDto>>()
            {
                StatusCode = 200,
                Success = true,
                Data = departmentsDTO
            };

        }
        public async Task<ApiResponse<DepartmentResponseDto>> GetById(int id, CancellationToken cancellationToken = default)
        {
            var department = await departmentRepo.GetById(id, cancellationToken);
            if (department == null)
            {
                return new ApiResponse<DepartmentResponseDto>()
                {
                    StatusCode = 404,
                    Success = false,
                    ErrorMessage = "department not found",


                };
            }


            var departmentDTO = _mapper.Map<DepartmentResponseDto>(department);
            return new ApiResponse<DepartmentResponseDto>()
            {
                StatusCode = 200,
                Success = true,
                Data = departmentDTO
            };

        }
        public async Task<ApiResponse<List<DepartmentResponseDto>>> GetAll(CancellationToken cancellationToken = default)
        {
            var departments = await departmentRepo.GetAll(cancellationToken);
            var departmentsDTO = _mapper.Map<List<DepartmentResponseDto>>(departments);
            return new ApiResponse<List<DepartmentResponseDto>>()
            {
                StatusCode = 200,
                Success = true,
                Data = departmentsDTO
            };

        }
        public async Task<ApiResponse<string>> AddNew(DepartmentRequestDto departmentDTO, CancellationToken cancellationToken)
        {
            var department = _mapper.Map<Department>(departmentDTO);
            await departmentRepo.Add(department, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return new ApiResponse<string>()
            {
                StatusCode = 201,
                Success = true,
                Data = "Department was created"

            };
        }

        public async Task<ApiResponse<string>> Remove(int departmentId, CancellationToken cancellationToken)
        {
            var entityToRemove = await departmentRepo.GetById(departmentId, cancellationToken);
            if (entityToRemove == null)
            {
                return new ApiResponse<string>()
                {
                    StatusCode = 404,
                    Success = false,
                    Data = "department not found"

                };
            }
            departmentRepo.Delete(entityToRemove);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return new ApiResponse<string>()
            {
                StatusCode = 200,
                Success = true,
                Data = "department was deleted"

            };
        }

        public async Task<ApiResponse<string>> Update(DepartmentRequestDto departmentDTO, CancellationToken cancellationToken)
        {
            var departmentToUpdate = await departmentRepo.GetById(departmentDTO.Id, cancellationToken);
            if (departmentToUpdate == null)
            {
                return new ApiResponse<string>()
                {
                    StatusCode = 404,
                    Success = false,
                    Data = "department not found"

                };
            }

            _mapper.Map(departmentDTO, departmentToUpdate);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return new ApiResponse<string>()
            {
                StatusCode = 200,
                Success = true,
                Data = "department was Updated"

            };
        }

    }
}
