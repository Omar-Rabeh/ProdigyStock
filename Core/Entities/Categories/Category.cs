using Core.Entities.Companies;
using Core.Entities.MasterProducts;
using Core.Entities.Products;

namespace Core.Entities.Categories;

public class Category : BaseEntity
{
    public Guid CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    
    public int CompanyId { get; set; }
    
    public Company Company { get; set; }
    
    public ICollection<MasterProduct> MasterProducts { get; set; } = new HashSet<MasterProduct>();

}