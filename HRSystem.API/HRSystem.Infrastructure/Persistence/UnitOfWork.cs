using HRSystem.Application.Interfaces;

namespace HRSystem.Infrastructure.Persistence
{
   public class UnitOfWork(AppDbContext _context):IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return _context.SaveChangesAsync(cancellationToken);
        }
    }
}
