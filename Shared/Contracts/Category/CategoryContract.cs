namespace Shared.Contracts.Category;

public class CategoryContract
{
     public Guid CategoryId { get; set; }
     public string Name { get; set; } = string.Empty;
     public string Company { get; set; } = string.Empty;
     public Guid CreatedBy { get; set; }
     public Guid ModifiedBy { get; set; }

     public DateTimeOffset CreatedOn { get; set; }
     public DateTimeOffset ModifiedOn { get; set; }
}