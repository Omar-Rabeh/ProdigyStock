using Core.Entities.Companies;
using Shared.Contracts.Company;

namespace Services.Mapping;

public  partial class MapperHelper
{
    public static Company ContractToDomain( CompanyOperationsContract contract)
        => new Company()
        {
            CompanyId = contract.CompanyId,
            Name = contract.Name,
        };
    
    public static CompanyContract DomainToContract( Company parm)
        => new CompanyContract()
        {
            CompanyId = parm.CompanyId,
            Name = parm.Name,
            CreatedBy = parm.CreatedBy,
            ModifiedBy = parm.ModifiedBy,
            CreatedOn =  parm.CreatedOn,
            ModifiedOn =  parm.ModifiedOn,
            
        };
}