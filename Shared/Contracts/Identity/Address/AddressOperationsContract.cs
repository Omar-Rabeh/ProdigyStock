namespace Shared.Contracts.Identity.Address;

public class AddressOperationsContract
{
    public string Name { get; set; } // e.g., "Home", "Work"
    public string Street { get; set; }
    public string City { get; set; }
    public string Country { get; set; }
    
    public string UserId { get; set; } // Foreign key to ApplicationUser
    
}