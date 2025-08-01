namespace Shared.Contracts.Identity;

public class RegisterOperationsContract
{
    public string FName { get; set; }
    public string LName { get; set; }
    public string Email { get; set; }
    public string? Password { get; set; }
    public string PhoneNumber { get; set; }
    public string Company { get; set; }
}