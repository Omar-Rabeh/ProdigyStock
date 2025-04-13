using System.Linq.Expressions;
using Core.Entities;
using Core.Interfaces;
using Core.Interfaces.Specifications;

namespace Core.Specifications;

public class Specification<TEntity> : ISpecifications<TEntity> where TEntity : BaseEntity
{
    public Expression<Func<TEntity, bool>> Cirteria { get; set; }
    public List<Expression<Func<TEntity, object>>> Includes { get; set; } = new();
    public Expression<Func<TEntity, object>> OrderBy { get; set; }
    public Expression<Func<TEntity, object>> OrderByDesc { get; set; }
    public IQueryable<TEntity> Query { get; set; }
    public bool IsPaginationEnable { get; set; }
    public int Take { get; set; }
    public int Skip { get; set; }

    
    public Specification()
    {
        
    }

    public Specification(Expression<Func<TEntity,bool>> cirteria)
    {
        Cirteria = cirteria;
    }
}