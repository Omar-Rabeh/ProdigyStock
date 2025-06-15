using Core.Entities.Companies;
using Core.Interfaces.Factories;
using Microsoft.AspNetCore.Identity;

namespace Core.Entities.IdentityCycle;

public class AppUser : IdentityUser , ITenantEntity
{
    
    public string FName { get; set; }
    public string LName { get; set; }
    public string Name { get; set; } // e.g., "John Doe"

    public UserType UserType { get; set; }
    public string CompanyId { get; set; }
    
    
    public ICollection<Address> Addresses { get; set; } = new HashSet<Address>();
    
}