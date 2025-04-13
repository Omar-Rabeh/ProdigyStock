using Core.Entities.Companies;

namespace Core.Entities.VariantTypes;

public class VariantType: BaseEntity
{
    public Guid VariantTypeId { get; set; }
    public string Name { get; set; } = string.Empty;
    
    public int CompanyId { get; set; }
    public Company Company { get; set; }
    
}