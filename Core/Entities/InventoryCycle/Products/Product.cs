using Core.Entities.Companies;
using Core.Entities.Inventories;
using Core.Entities.MasterProducts;
using Core.Entities.OrderDetails;
using Core.Entities.Transactions;
using Core.Entities.VariantDimensions;
using Core.Interfaces.Factories;

namespace Core.Entities.Products;

public class Product : BaseEntity,ITenantEntity
{
    public Guid ProductId     { get; set; }
    public string Name        { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string PictureUrl  { get; set; } = string.Empty;
    
    public float Length { get; set; }
    public float Width  { get; set; }
    public float Height { get; set; }
    public float Weight { get; set; }

    public decimal UnitPrice      { get; set; }
    public decimal TaxCost        { get; set; }
    public decimal ProfitPerUnit  { get; set; }
    public decimal ProductionCost { get; set; }
    
    // RelationShip
    public int MasterProductId         { get; set; }
    public MasterProduct MasterProduct { get; set; }

    public string CompanyId   { get; set; }
    public Company Company { get; set; }

    public ICollection<VariantDimension> VariantDimensions { get; set; } = new HashSet<VariantDimension>();
    public ICollection<Inventory>        Inventories       { get; set; } = new HashSet<Inventory>();
    public ICollection<Transaction>      Transactions      { get; set; } = new HashSet<Transaction>();
    public ICollection<OrderDetail>      OrderDetails      { get; set; } = new HashSet<OrderDetail>();
    

}