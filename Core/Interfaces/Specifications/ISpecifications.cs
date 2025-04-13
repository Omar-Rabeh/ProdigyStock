using System.Linq.Expressions;
using Core.Entities;

namespace Core.Interfaces.Specifications;

public interface ISpecifications <TEntity> where TEntity : BaseEntity
{
    Expression< Func<TEntity, bool> >? Cirteria { get; set; }
    List<Expression< Func<TEntity,object>>> Includes { get; set; }
    Expression<Func<TEntity,object>>? OrderBy { get; set; }
    Expression<Func<TEntity,object>>? OrderByDesc { get; set; }
    IQueryable<TEntity>? Query { get; set; }
    bool IsPaginationEnable { get; set; }
    int Take { get; set; }
    int Skip { get; set; }
}