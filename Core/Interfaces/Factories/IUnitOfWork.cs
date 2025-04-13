using Core.Entities;
using Core.Interfaces.Repositories;

namespace Core.Interfaces.Factories;

public interface IUnitOfWork : IAsyncDisposable
{
    IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity;
    Task<int> CompleteAsync();
}