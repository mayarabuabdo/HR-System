using HRSystem.Domain.Common;

namespace HRSystem.Application.Interfaces.Repositories
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        Task<T?> GetById(int id, CancellationToken cancellationToken=default);

        Task<List<T>> GetAll(CancellationToken cancellationToken = default);

        Task Add(T entity, CancellationToken cancellationToken = default);


       void Delete(T entity, CancellationToken cancellationToken = default);

        IQueryable<T> Query();
    }
}
