using System.Linq.Expressions;
using Core.Specifications;

namespace Core.Entities.Products.Specifications;

public class SingleProductSpecifications : Specification<Product>
{

    public SingleProductSpecifications(Guid productId , List<Expression<Func<Product,object>>>? includes = null) :base(product => product.ProductId == productId)
    {
        if (includes != null)
        {
            Includes.AddRange(includes); 
        }
    }
}