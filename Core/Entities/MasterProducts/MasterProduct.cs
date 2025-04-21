using Core.Entities.Categories;
using Core.Entities.Companies;
using Core.Entities.Products;
using Core.Interfaces.Factories;

namespace Core.Entities.MasterProducts;

public class MasterProduct : BaseEntity,ITenantEntity
{
    public Guid MasterProductId { get; set; }
    public string Name { get; set; } = string.Empty;

    public int CategoryId { get; set; }
    public Category Category { get; set; }

    public string CompanyId { get; set; }
    public Company Company { get; set; }

    public ICollection<Product> Products { get; set; } = new HashSet<Product>();
}