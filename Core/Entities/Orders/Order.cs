using Core.Entities.Companies;
using Core.Entities.OrderDetails;
using Core.Interfaces.Factories;

namespace Core.Entities.Orders;

public class Order : BaseEntity,ITenantEntity
{
    public Guid OrderId { get; set; }
    public Guid CustomerId { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }

    public OrderStatus OrderStatus { get; set; } = OrderStatus.Pending;// need more

    public Company Company { get; set; }
    public string CompanyId { get; set; }

    public ICollection<OrderDetail> OrderDetails { get; set; }= new HashSet<OrderDetail>();
}