using System.Linq.Expressions;
using Core.Specifications;

namespace Core.Entities.Products.Specifications;

public class ProductsSpecifications :Specification<Product>
{
    public ProductsSpecifications(List<Expression<Func<Product,object>>>? includes = null ) :base()
    {
        
        if (includes != null)
         Includes.AddRange(includes);
    }
    
}