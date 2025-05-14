using Core.Entities.Inventories;
using Microsoft.EntityFrameworkCore;
using Shared.Contracts.Inventory;

namespace Services.Mapping;

public partial class MapperHelper
{
    public static Inventory ContractToDomain(InventoryOperationsContract contract)
        => new Inventory()
        {
        
             Quantity     = contract.Quantity,  
             ReorderLevel = contract.ReorderLevel,
             SafetyStock  = contract.SafetyStock,
             LeadTime     = contract.LeadTime,
        };
    
    
    public static InventoryContract DomainToContract(Inventory contract)
        => new InventoryContract()
        {
            InventoryId = contract.InventoryId,
            WarehouseId = contract.Warehouse is not null ? contract.Warehouse.WarehouseId : Guid.Empty,
            ProductId   = contract.Product is not null   ? contract.Product.ProductId : Guid.Empty,
            
            Quantity     = contract.Quantity,  
            ReorderLevel = contract.ReorderLevel,
            SafetyStock  = contract.SafetyStock,
            LeadTime     = contract.LeadTime,
            
            LastUpdated =  contract.LastUpdated,
            
        };

    public static void UpdateInventory(InventoryOperationsContract contract, Inventory inventory)
    {
           inventory.Quantity = contract.Quantity;
           inventory.ReorderLevel = contract.ReorderLevel;
           inventory.SafetyStock = contract.SafetyStock;
           inventory.LeadTime = contract.LeadTime;
           inventory.LastUpdated = DateTimeOffset.Now;
    }
    
}