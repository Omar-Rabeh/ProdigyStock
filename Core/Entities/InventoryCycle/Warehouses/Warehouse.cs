using Core.Entities.Companies;
using Core.Entities.Inventories;
using Core.Entities.Transactions;
using Core.Interfaces.Factories;

namespace Core.Entities.Warehouses;

public class Warehouse: BaseEntity,ITenantEntity
{
    public Guid WarehouseId { get; set; }
    public string Name { get; set; } = string.Empty;
    public Location Location { get; set; } 
    public decimal Capacity { get; set; }
    public Guid ManagerId { get; set; }

    public string CompanyId { get; set; }
    public Company Company { get; set; }

    public ICollection<Inventory> Inventories { get; set; } = new HashSet<Inventory>();
    public ICollection<Transaction> Transactions { get; set; } = new HashSet<Transaction>();
    
}