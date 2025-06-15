using Core.Entities.Companies;
using Core.Interfaces.Factories;

namespace Core.Entities.IdentityCycle;

public class Address : BaseEntity,ITenantEntity
{
  //  public int    Id { get; set; }
    public string Name { get; set; } // e.g., "Home", "Work"
    public string Street { get; set; }
    public string City { get; set; }
    public string Country { get; set; }
    
    public string UserId { get; set; } // Foreign key to ApplicationUser
    public AppUser AppUser { get; set; } // Navigation property
    
    public string CompanyId { get; set; }
    
   // public Company Company { get; set; }
}