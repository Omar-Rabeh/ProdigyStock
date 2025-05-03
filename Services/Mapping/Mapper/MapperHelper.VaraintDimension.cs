using Core.Entities.VariantDimensions;
using Shared.Contracts.VariantDimension;

namespace Services.Mapping;

public partial class MapperHelper
{
    public static VariantDimension ContractToDomain( VariantDimensionOperationsContract contract)
        => new VariantDimension()
        {
            Value = contract.Value,
        };
    
    public static VariantDimensionContract DomainToContract( VariantDimension contract)
        => new VariantDimensionContract()
        {
            Value         =  contract.Value,
            ProductId     =  contract.Product is null     ? Guid.Empty : contract.Product.ProductId,
            VariantTypeId =  contract.VariantType is null ? Guid.Empty :contract.VariantType.VariantTypeId,
            
        };

    public static void UpdateVariantDimension(VariantDimension parm , VariantDimensionOperationsContract operations)
    {
        parm.Value     = operations.Value;
    }

}