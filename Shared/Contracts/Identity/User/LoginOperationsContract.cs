using System.ComponentModel.DataAnnotations;

namespace Shared.Contracts.Identity;

public class LoginOperationsContract
{
    [Required]
    [EmailAddress]
    public string Email { get; set; }
    [Required]
    public string Password { get; set; }
    
    [Required]
    public string Company { get; set; }
}