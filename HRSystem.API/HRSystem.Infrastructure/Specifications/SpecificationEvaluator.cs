using Microsoft.EntityFrameworkCore;
using HRSystem.Application.Specifications;
namespace HRSystem.Infrastructure.Specifications
{
   public static class SpecificationEvaluator<T> where T : class
    {
        public static IQueryable<T> GetQuery(IQueryable<T> query, BaseSpecification<T> spec)
        {
            foreach (var include in spec.Includes)
            {
                query = query.Include(include);
            }

            if (spec.Criteria != null)
            {
                query = query.Where(spec.Criteria);
            }

            if (spec.OrderBy != null)
            {
                query = spec.IsDescending ? query.OrderByDescending(spec.OrderBy): query.OrderBy(spec.OrderBy);
            }
            query = query.Skip(spec.Skip).Take(spec.Take);

            return query;


        }
    }
}
