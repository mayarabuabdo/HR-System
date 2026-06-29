using HRSystem.Application.Common.Models;
using HRSystem.Application.DTOs.Department;

namespace HRSystem.Application.Interfaces.IServices
{
    public interface IDepartmentServices
    {
        Task<ApiResponse<string>> AddNew(DepartmentRequestDto departmentDTO, CancellationToken cancellationToken);
        Task<ApiResponse<List<DepartmentResponseDto>>> GetAll(CancellationToken cancellationToken = default);
        Task<ApiResponse<DepartmentResponseDto>> GetById(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<List<DepartmentResponseDto>>> GetBySpecification(DepartmentQueries query, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> Remove(int departmentId, CancellationToken cancellationToken);
        Task<ApiResponse<string>> Update(DepartmentRequestDto departmentDTO, CancellationToken cancellationToken);
    }
}