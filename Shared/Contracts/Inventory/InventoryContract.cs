namespace Shared.Contracts.Inventory;

public class InventoryContract
{
    public Guid InventoryId { get; set; }
    public Guid ProductId { get; set; }
    public Guid WarehouseId { get; set; }
    
    public decimal Quantity { get; set; }
    public decimal ReorderLevel { get; set; }
    public decimal SafetyStock { get; set; }
    public int LeadTime { get; set; } 
    
    public DateTimeOffset LastUpdated { get; set; }
    
    
}