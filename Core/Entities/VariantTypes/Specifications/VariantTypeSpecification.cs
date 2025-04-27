using Core.Specifications;

namespace Core.Entities.VariantTypes.Specifications;

public class VariantTypeSpecification : Specification<VariantType>
{
    public VariantTypeSpecification()
    {
        
    }

    public VariantTypeSpecification(Guid variantTypeId) : base( x => x.VariantTypeId == variantTypeId)
    {
        
    }
    
}