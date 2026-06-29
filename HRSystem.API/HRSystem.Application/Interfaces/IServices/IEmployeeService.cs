using HRSystem.Application.Common.Models;
using HRSystem.Application.DTOs.Employee;

namespace HRSystem.Application.Interfaces.IServices
{
    public interface IEmployeeService
    {
        Task<ApiResponse<string>> AddNew(EmployeeRequestDto employeeDTO, CancellationToken cancellationToken);
        Task<ApiResponse<List<EmployeeResponseDto>>> GetAll(CancellationToken cancellationToken = default);
        Task<ApiResponse<EmployeeResponseDto>> GetById(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<List<EmployeeResponseDto>>> GetBySpecification(EmployeeQueries query, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> Remove(int employeeId, CancellationToken cancellationToken);
        Task<ApiResponse<string>> Update(EmployeeRequestDto employeeDTO, CancellationToken cancellationToken);
    }
}