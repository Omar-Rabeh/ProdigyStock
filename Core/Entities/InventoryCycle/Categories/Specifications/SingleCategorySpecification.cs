using System.Linq.Expressions;
using Core.Specifications;

namespace Core.Entities.Categories.Specifications;

// public class SingleCategorySpecification(Guid id) : Specification<Category>(x => x.CategoryId == id);
public class SingleCategorySpecification : Specification<Category>
{


    public SingleCategorySpecification(Guid id ) : base(x => x.CategoryId == id)
    {
    }
    public SingleCategorySpecification(Guid id ,List<Expression<Func<Category,object>>> include) : base(x => x.CategoryId == id)
    {
        Includes.AddRange(include);
      //  include.Add(x => x.MasterProducts.);
    }
}
