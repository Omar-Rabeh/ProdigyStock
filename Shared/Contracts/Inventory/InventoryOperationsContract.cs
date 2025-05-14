namespace Shared.Contracts.Inventory;

public class InventoryOperationsContract
{
    public Guid ProductId { get; set; }
    public Guid WarehouseId { get; set; }
    
    public decimal Quantity { get; set; }
    public decimal ReorderLevel { get; set; }
    public decimal SafetyStock { get; set; }
    public int LeadTime { get; set; } 
    
}