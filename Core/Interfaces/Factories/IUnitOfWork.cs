using Core.Entities;
using Core.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Core.Interfaces.Factories;

public interface IUnitOfWork<TContext>: IAsyncDisposable where TContext : DbContext
{
    IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity;
    Task<int> CompleteAsync();
}