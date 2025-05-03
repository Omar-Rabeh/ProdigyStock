using Core.Specifications;

namespace Core.Entities.VariantDimensions.Specifications;

public class VariantDimensionSpecification :Specification<VariantDimension>
{
    public VariantDimensionSpecification()
    {
        Includes.Add(x => x.Product);
        Includes.Add(x => x.VariantType);
    }

    public VariantDimensionSpecification( Guid productId , Guid variantTypeId ) 
        : base(x => x.Product.ProductId == productId && x.VariantType.VariantTypeId == variantTypeId)
    {
        Includes.Add(x => x.Product);
        Includes.Add(x => x.VariantType);
    }
}