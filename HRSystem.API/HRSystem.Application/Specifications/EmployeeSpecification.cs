using HRSystem.Application.DTOs.Employee;
using HRSystem.Domain.Entities;

namespace HRSystem.Application.Specifications
{
    public class EmployeeSpecification: BaseSpecification<Employee>
    {
        public EmployeeSpecification(EmployeeQueries employeeQueries)
        {
            Criteria = e =>
    (string.IsNullOrEmpty(employeeQueries.FirstName) ||
     e.FirstName.ToLower().Contains(employeeQueries.FirstName.ToLower()))

    &&

    (string.IsNullOrEmpty(employeeQueries.LastName) ||
     e.LastName.ToLower().Contains(employeeQueries.LastName.ToLower()))

    &&

    (string.IsNullOrEmpty(employeeQueries.PhoneNumber) ||
     e.PhoneNumber == employeeQueries.PhoneNumber)

    &&

    (string.IsNullOrEmpty(employeeQueries.Email) ||
     e.Email.ToLower() == employeeQueries.Email.ToLower())

    &&

    (!employeeQueries.DepartmentId.HasValue ||
     e.DepartmentId == employeeQueries.DepartmentId)

    &&

    (!employeeQueries.DateOfBirth.HasValue ||
     e.DateOfBirth == employeeQueries.DateOfBirth);

            Includes.Add(e => e.Department);

            if (!string.IsNullOrEmpty(employeeQueries.SortBy))
            {
                OrderBy =e=> employeeQueries.SortBy;
                IsDescending = employeeQueries.IsDescending;

            }
            ApplyPaging(employeeQueries.PageNumber, employeeQueries.PageSize);

        }
    }
}
