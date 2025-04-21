using Core.Entities.Companies;
using Core.Interfaces.Factories;

namespace Core.Entities.VariantTypes;

public class VariantType: BaseEntity,ITenantEntity
{
    public Guid VariantTypeId { get; set; }
    public string Name { get; set; } = string.Empty;
    
    public string CompanyId { get; set; }
    public Company Company { get; set; }
    
}