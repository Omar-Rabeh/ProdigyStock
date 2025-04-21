namespace Shared.Contracts.Company;

public class CompanyContract
{
    public string CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    
    
    public Guid CreatedBy { get; set; }
    public Guid ModifiedBy { get; set; }

    public DateTimeOffset CreatedOn { get; set; }
    public DateTimeOffset ModifiedOn { get; set; }
}