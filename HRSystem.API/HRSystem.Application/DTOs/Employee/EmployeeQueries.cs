using HRSystem.Application.Common.Models;

namespace HRSystem.Application.DTOs.Employee
{
    public class EmployeeQueries: BaseQuery
    {
        public string? FirstName { get; set; } 

        public string? LastName { get; set; }

        public string? Email { get; set; } 

        public string? PhoneNumber { get; set; } 

        public DateTime? DateOfBirth { get; set; }

        public DateTime? HireDate { get; set; }

        public decimal? Salary { get; set; }

        public int? DepartmentId { get; set; }
    }
}
