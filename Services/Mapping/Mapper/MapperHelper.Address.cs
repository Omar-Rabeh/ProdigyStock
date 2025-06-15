using Core.Entities.IdentityCycle;
using Shared.Contracts.Identity.Address;

namespace Services.Mapping;

public partial class MapperHelper
{
    public static Address ContractToDomain(AddressOperationsContract parm)
        => new Address
        {
            Name    = parm.Name,
            Street  = parm.Street,
            City    = parm.City,
            Country = parm.Country, 
            
        };
    
    public static AddressContract DomainToContract(Address parm)
        => new AddressContract
        {
            Id        = parm.Id,
            Name      = parm.Name,
            Street    = parm.Street,
            City      = parm.City,
            Country   = parm.Country,
            UserId    = parm.UserId,
            CompanyId = parm.CompanyId,
        };
    
    public static void Update( Address address , AddressOperationsContract contract)
    {
        address.Name        = contract.Name;
        address.Street      = contract.Street;
        address.City        = contract.City;
        address.Country     = contract.Country;
    }
}