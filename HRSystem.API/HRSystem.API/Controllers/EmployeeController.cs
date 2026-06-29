using HRSystem.Application.DTOs.Employee;
using HRSystem.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;

namespace HRSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController(IEmployeeService employeeService) : ControllerBase
    {
        [HttpGet("GetAll")]
        public async Task<ActionResult<List<EmployeeResponseDto>>> GetAll(CancellationToken cancellationToken = default)
        {
            var employees = await employeeService.GetAll(cancellationToken);

            return Ok(employees);
        }

        [HttpGet("GetById")]
        public async Task<ActionResult<EmployeeResponseDto>> GetById(int id, CancellationToken cancellationToken = default)
        {
            var employee = await employeeService.GetById(id, cancellationToken);

            return Ok(employee);
        }




        [HttpPost("GetBySpecification")]
        public async Task<ActionResult<List<EmployeeResponseDto>>> GetBySpecification(EmployeeQueries employeeQueries, CancellationToken cancellationToken = default)
        {
            var employees = await employeeService.GetBySpecification(employeeQueries, cancellationToken);

            return Ok(employees);
        }

        [HttpPost("Create")]
        public async Task<ActionResult<string>> Create(EmployeeRequestDto employeeRequest, CancellationToken cancellationToken = default)
        {
            var employee = await employeeService.AddNew(employeeRequest, cancellationToken);

            return Ok(employee);
        }

        [HttpPut("Update")]
        public async Task<ActionResult<string>> Update(EmployeeRequestDto employeeRequest, CancellationToken cancellationToken = default)
        {
            var employee = await employeeService.Update(employeeRequest, cancellationToken);

            return Ok(employee);
        }

        [HttpDelete("Delete")]
        public async Task<ActionResult<string>> Delete(int id, CancellationToken cancellationToken = default)
        {
            var employee = await employeeService.Remove(id,cancellationToken);

            return Ok(employee);
        }


    }
}
