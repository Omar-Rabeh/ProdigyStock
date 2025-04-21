using Core.Entities.Companies;
using Core.Entities.Products;
using Core.Entities.VariantTypes;
using Core.Interfaces.Factories;

namespace Core.Entities.VariantDimensions;

public class VariantDimension : BaseEntity,ITenantEntity
{
    public Guid VariantDimensionId { get; set; }
    public string Value { get; set; } = string.Empty;
    
    // relations
    public int ProductId { get; set; }
    public Product Product { get; set; }

    public int VariantTypeId { get; set; }
    public VariantType VariantType { get; set; }

    public string CompanyId { get; set; }
    public Company Company { get; set; }
}