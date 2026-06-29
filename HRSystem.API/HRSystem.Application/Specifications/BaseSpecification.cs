using System.Linq.Expressions;

namespace HRSystem.Application.Specifications
{
    public abstract class BaseSpecification<T> 
    {
        public Expression<Func<T, bool>>? Criteria { get; protected set; }

        public List<Expression<Func<T, object>>> Includes { get; } = new();

        public Expression<Func<T, object>>? OrderBy { get; protected set; }

        public bool IsDescending { get; protected set; }

        public int Skip { get; protected set; }
        public int Take { get; protected set; }

        protected void ApplyPaging(int pageNumber, int pageSize)
        {
            Skip = (pageNumber - 1) * pageSize;
            Take = pageSize;
        }
    }
}
