using Core.Entities.Categories;
using Core.Entities.Inventories;
using Core.Entities.OrderDetails;
using Core.Entities.Orders;
using Core.Entities.Warehouses;

namespace Core.Entities.Companies;

public class Company : BaseEntity
{
    public string CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<Category> Categories { get; set; } = new HashSet<Category>();
    public ICollection<Inventory> Inventories { get; set; } = new HashSet<Inventory>();
    public ICollection<Warehouse> Warehouses { get; set; } = new HashSet<Warehouse>();

    public ICollection<Order> Orders { get; set; }  = new HashSet<Order>();
    public ICollection<OrderDetail> OrderDetails { get; set; } = new HashSet<OrderDetail>();
    
}