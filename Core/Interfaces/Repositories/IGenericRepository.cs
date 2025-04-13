using Core.Entities;
using Core.Interfaces.Specifications;

namespace Core.Interfaces.Repositories;

public interface IGenericRepository <TEntity> where TEntity : BaseEntity 
{
    Task AddAsync(TEntity entity);
    void Update(TEntity entity);
    void Delete(TEntity entity);
    
    Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecifications<TEntity> specifications);
    Task<TEntity> GetAsync(ISpecifications<TEntity> specifications);
    Task<int> GetCount(ISpecifications<TEntity> specifications);
    
}