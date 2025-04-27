using Core.Entities.VariantTypes;
using Shared.Contracts.VariantType;

namespace Services.Mapping;

public partial class MapperHelper
{
    public static VariantType ContractToDomain( VariantTypeOperationsContract contract)
        => new VariantType()
        {
            Name = contract.Name,
            VariantTypeId = Guid.NewGuid()
            
        };
    
    public static VariantTypeContract DomainToContract( VariantType contract)
        => new VariantTypeContract()
        {
            Name = contract.Name,
            VariantTypeId = contract.VariantTypeId,
            
        };
   
}