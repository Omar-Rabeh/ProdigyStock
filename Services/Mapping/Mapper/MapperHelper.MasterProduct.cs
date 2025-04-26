using Core.Entities.MasterProducts;
using Shared.Contracts.MasterProduct;

namespace Services.Mapping;

public partial class MapperHelper
{
    public static MasterProduct ContractToDomain(MasterProductOperationsContract contract)
        => new MasterProduct()
        {
            Name = contract.Name,
            MasterProductId = Guid.NewGuid(),
          //  CreatedBy = Guid.Empty,
          //  CreatedOn = DateTime.Now,
          //  ModifiedBy = Guid.Empty,
           // ModifiedOn = DateTimeOffset.Now,
        };
    
    public static MasterProductContract DomainToContract(MasterProduct contract)
        => new MasterProductContract()
        {
            MasterProductId = contract.MasterProductId,
            Name = contract.Name,
            CategoryId = contract.Category is not null? contract.Category.CategoryId : Guid.Empty

        };
}