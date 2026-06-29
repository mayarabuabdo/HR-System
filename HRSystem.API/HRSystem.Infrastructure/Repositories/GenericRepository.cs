using HRSystem.Application.Interfaces.Repositories;
using HRSystem.Application.Specifications;
using HRSystem.Domain.Common;
using HRSystem.Infrastructure.Persistence;
using HRSystem.Infrastructure.Specifications;
using Microsoft.EntityFrameworkCore;
namespace HRSystem.Infrastructure.Repositories
{
    public class GenericRepository<T>:IGenericRepository<T> where T : BaseEntity
    {
        private readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }
        public async Task<T?> GetById(int id, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FindAsync(id);
          
        }
        public async Task<List<T>> GetAll(CancellationToken cancellationToken = default)
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<List<T>> GetBySpecification(BaseSpecification<T>  spec, CancellationToken cancellationToken = default)
        {
            var query = SpecificationEvaluator<T>
           .GetQuery(_dbSet.AsQueryable(), spec);

            return await query.ToListAsync();
        }
        public async Task Add(T entity, CancellationToken cancellationToken = default)
        {
            entity.CreatedAt = DateTime.UtcNow;

            await _dbSet.AddAsync(entity);
          
        }

        public void  Delete(T entity, CancellationToken cancellationToken = default)
        {
           _dbSet.Remove(entity); 
        }

       
    }
}
