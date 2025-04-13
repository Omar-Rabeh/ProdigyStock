using Core.Entities.Companies;
using Core.Entities.Products;
using Core.Entities.VariantTypes;

namespace Core.Entities.VariantDimensions;

public class VariantDimension : BaseEntity
{
    public Guid VariantDimensionId { get; set; }
    public string Value { get; set; } = string.Empty;
    
    // relations
    public int ProductId { get; set; }
    public Product Product { get; set; }

    public int VariantTypeId { get; set; }
    public VariantType VariantType { get; set; }

    public int CompanyId { get; set; }
    public Company Company { get; set; }
}