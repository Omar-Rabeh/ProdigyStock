using System.Transactions;
using Core.Entities.Companies;
using Core.Entities.Products;
using Core.Entities.Warehouses;

namespace Core.Entities.Inventories;

public class Inventory : BaseEntity
{
    public Guid InventoryId { get; set; }
    public decimal Quantity { get; set; }
    public decimal ReorderLevel { get; set; }
    public decimal SafetyStock { get; set; }
    public int LeadTime { get; set; } 
    public DateTimeOffset LastUpdated { get; set; }
    
    // Relations
    
    public int CompanyId { get; set; }
    public Company Company { get; set; }

    public int ProductId { get; set; }
    public Product Product { get; set; }

    public int WarehouseId { get; set; }
    public Warehouse Warehouse { get; set; }
    
}