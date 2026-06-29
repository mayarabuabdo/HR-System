using HRSystem.Application.DTOs.Department;
using HRSystem.Domain.Entities;

namespace HRSystem.Application.Specifications
{
    public class DepartmentSpecification:BaseSpecification<Department>
    {
        public DepartmentSpecification(DepartmentQueries departmentQueries) {

            Criteria = e => (string.IsNullOrEmpty(departmentQueries.Name) || e.Name.ToLower().Contains(departmentQueries.Name.ToLower()) );
            ApplyPaging(departmentQueries.PageNumber, departmentQueries.PageSize);

        }
    }
}
