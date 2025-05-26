using Core.Specifications;

namespace Core.Entities.Orders.Specifications;

public class SingleOrderSpecifications :Specification<Order>
{
    public SingleOrderSpecifications(Guid orderId) : base(x => x.OrderId == orderId)
    {
        
    }
}