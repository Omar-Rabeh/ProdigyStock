using Core.Entities;
using Core.Interfaces;
using Core.Interfaces.Repositories;
using Core.Interfaces.Specifications;
using Core.Specifications;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

//public class GenericRepository<TEntity>(AppDbContext context) : IGenericRepository<TEntity> where TEntity : BaseEntity
public class GenericRepository<TEntity,TContext>(TContext context) : IGenericRepository<TEntity> where TEntity : BaseEntity  where TContext : DbContext
{
    //private readonly AppDbContext _context = context;
    private readonly TContext _context = context;

    public async Task AddAsync(TEntity entity)
        => await _context.Set<TEntity>().AddAsync(entity);

    public  void Update(TEntity entity)
        =>  _context.Set<TEntity>().Update(entity); 

    public void Delete(TEntity entity)
        => _context.Set<TEntity>().Remove(entity);

    public async Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecifications<TEntity> specifications)
    => /*await _context.Set<TEntity>().ToListAsync();*/ await Query(specifications).ToListAsync();

    
    public async Task<IReadOnlyList<TEntity>> GetAll()
        =>await _context.Set<TEntity>().ToListAsync();
    
    public async Task<TEntity> GetAsync(ISpecifications<TEntity> specifications)
     => await Query(specifications).FirstOrDefaultAsync();


    public async Task<int> GetCount(ISpecifications<TEntity> specifications)
    => await Query(specifications).CountAsync();
    
    private IQueryable<TEntity> Query(ISpecifications<TEntity> specification)
    => _context.Set<TEntity>().DynamicQueryable(specification) ;//.DynamicQueryable(specification);
    
}