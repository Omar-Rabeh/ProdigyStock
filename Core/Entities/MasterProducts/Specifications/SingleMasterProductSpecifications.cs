using Core.Specifications;

namespace Core.Entities.MasterProducts.Specifications;

public class SingleMasterProductSpecifications//(Guid MasterProductId)
    : Specification<MasterProduct>//(x => x.MasterProductId == MasterProductId)
{
    public SingleMasterProductSpecifications(Guid MasterProductId) : base(x => x.MasterProductId == MasterProductId)
    {
        Includes.Add(x => x.Category);
    }
}
