using System.Collections;
using Core.Entities;
using Core.Interfaces;
using Core.Interfaces.Factories;
using Core.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class UnitOfWork<TContext>(TContext context) : IUnitOfWork<TContext> where TContext : DbContext
{
    private  TContext _context = context;
    private readonly Hashtable _repositories = new ();

    public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity
    {
        var type = typeof(TEntity).Name;
        
        if (!_repositories.ContainsKey(type))
        {
            var repository = new GenericRepository<TEntity,TContext>(_context);
            _repositories.Add(type,repository);
        }
        
        return _repositories[type] as IGenericRepository<TEntity>;
        
    }

    public async Task<int> CompleteAsync()
        => await _context.SaveChangesAsync();
    
    public async ValueTask DisposeAsync()
        => await _context.DisposeAsync();
}