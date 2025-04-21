using Core.Entities.Categories;
using Core.Entities.Companies;
using Shared.Contracts.Category;
using Shared.Contracts.Company;

namespace Services.Mapping;

public partial class MapperHelper
{
    public static Category ContractToDomain( CategoryOperationsContract contract)
        => new Category()
        {
            Name = contract.Name,
           // CategoryId = Guid.NewGuid(),
            //CreatedOn = DateTimeOffset.Now
            
        };
    
    public static CategoryContract DomainToContract( Category parm)
        => new CategoryContract()
        {
            CategoryId = parm.CategoryId,
            Name = parm.Name,
            CreatedBy = parm.CreatedBy,
            ModifiedBy = parm.ModifiedBy,
            CreatedOn =  parm.CreatedOn,
            ModifiedOn =  parm.ModifiedOn,
            
        };
}