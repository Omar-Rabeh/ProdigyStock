using Core.Entities;
using Core.Interfaces;
using Core.Interfaces.Specifications;
using Microsoft.EntityFrameworkCore;

namespace Core.Specifications;

public static class EvaluateSpecifications 
{
    public static IQueryable<TEntity> DynamicQueryable<TEntity>(this IQueryable<TEntity> query , ISpecifications<TEntity> spec) where TEntity : BaseEntity
    {
      var x =  query.ToList();
        
        var q = query ?? throw new ArgumentNullException("########  Query is null ####### ");
        
        query = spec.Cirteria is not null ? query.Where(spec.Cirteria) : query;
        
        query = spec.OrderBy is not null  ? query.OrderBy(spec.OrderBy) : query;
        
        query = spec.OrderByDesc is not null  ? query.OrderBy(spec.OrderByDesc) : query;
        
        query = spec.IsPaginationEnable ? query.Skip(spec.Skip).Take(spec.Take) :query;
        
        query = spec.Includes.Any()  ? spec.Includes.Aggregate(query, (current, expresstion) => current.Include(expresstion)) 
                                    : query;
        
        return query;
    }
    
    
}