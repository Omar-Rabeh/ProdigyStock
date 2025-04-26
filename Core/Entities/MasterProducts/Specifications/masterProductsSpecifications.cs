using Core.Specifications;

namespace Core.Entities.MasterProducts.Specifications;

public class MasterProductsSpecifications : Specification<MasterProduct> //(): Specification<MasterProduct>()
{
    public MasterProductsSpecifications() : base()
    {
        Includes.Add(x=> x.Category);
    }
}
