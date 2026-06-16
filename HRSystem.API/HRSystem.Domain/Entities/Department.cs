

using HRSystem.Domain.Common;

namespace HRSystem.Domain.Entities
{
    public class Department:BaseEntity
    {
        public string Name { get; set; } = null!;

        public ICollection<Employee> Employees { get; set; }
       
    }
}
