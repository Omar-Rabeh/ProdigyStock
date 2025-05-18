using Core.Specifications;

namespace Core.Entities.OrderDetails.Specifications;

public class OrderDetailsSpecifications :Specification<OrderDetail>
{
    public OrderDetailsSpecifications():base()
    {
        Includes.Add(o => o.Product);
        Includes.Add(o => o.Order);
        
        
    }
}