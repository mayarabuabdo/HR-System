using HRSystem.Application.DTOs.Department;
using HRSystem.Application.DTOs.Employee;
using HRSystem.Application.Interfaces.IServices;
using HRSystem.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace HRSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController(IDepartmentServices departmentServices) : ControllerBase
    {

        [HttpGet("GetAll")]
        public async Task<ActionResult<List<DepartmentResponseDto>>> GetAll(CancellationToken cancellationToken = default)
        {
            var departments = await departmentServices.GetAll(cancellationToken);

            return Ok(departments);
        }


        [HttpGet("GetById")]
        public async Task<ActionResult<DepartmentResponseDto>> GetById(int id, CancellationToken cancellationToken = default)
        {
            var department = await departmentServices.GetById(id, cancellationToken);

            return Ok(department);
        }


        [HttpPost("GetBySpecification")]
        public async Task<ActionResult<List<DepartmentResponseDto>>> GetBySpecification(DepartmentQueries departmentQueries, CancellationToken cancellationToken = default)
        {
            var departments = await departmentServices.GetBySpecification(departmentQueries, cancellationToken);

            return Ok(departments);
        }

        [HttpPost("Create")]
        public async Task<ActionResult<string>> Create(DepartmentRequestDto departmentRequest, CancellationToken cancellationToken = default)
        {
            var department = await departmentServices.AddNew(departmentRequest, cancellationToken);

            return Ok(department);
        }


        [HttpPut("Update")]
        public async Task<ActionResult<string>> Update(DepartmentRequestDto departmentRequest, CancellationToken cancellationToken = default)
        {
            var department = await departmentServices.Update(departmentRequest, cancellationToken);

            return Ok(department);
        }



        [HttpDelete("Delete")]
        public async Task<ActionResult<string>> Delete(int id, CancellationToken cancellationToken = default)
        {
            var department = await departmentServices.Remove(id, cancellationToken);

            return Ok(department);
        }
    }
}
