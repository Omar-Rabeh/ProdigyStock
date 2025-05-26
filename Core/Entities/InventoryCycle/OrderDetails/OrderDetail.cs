using Core.Entities.Companies;
using Core.Entities.Orders;
using Core.Entities.Products;
using Core.Entities.Transactions;
using Core.Interfaces.Factories;

namespace Core.Entities.OrderDetails;

public class OrderDetail:BaseEntity ,ITenantEntity
{
    public Guid OrderDetailId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }

    public string CompanyId { get; set; }
    public Company Company { get; set; }

    public int OrderId { get; set; }
    public Order Order { get; set; }

    public int ProductId { get; set; }
    public Product Product { get; set; }
    
    public ICollection<Transaction> Transactions { get; set; } = new HashSet<Transaction>();
    
}