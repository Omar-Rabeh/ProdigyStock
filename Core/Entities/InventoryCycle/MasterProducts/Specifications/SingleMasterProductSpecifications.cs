using System.Linq.Expressions;
using Core.Specifications;

namespace Core.Entities.MasterProducts.Specifications;

public class SingleMasterProductSpecifications//(Guid MasterProductId)
    : Specification<MasterProduct>//(x => x.MasterProductId == MasterProductId)
{
    public SingleMasterProductSpecifications(Guid MasterProductId) : base(x => x.MasterProductId == MasterProductId)
    {
        Includes.Add(x => x.Category);
    }
    
    public SingleMasterProductSpecifications(Guid MasterProductId,List<Expression<Func<MasterProduct,object>>>? include ) : base(x => x.MasterProductId == MasterProductId)
    {
        if (include != null)
        {
            Includes.AddRange(include);
        }
    }
}
