using Core.Specifications;

namespace Core.Entities.OrderDetails.Specifications;

public class SingleOrderDetailsSpecifications : Specification<OrderDetail>
{
    public SingleOrderDetailsSpecifications(Guid orderDetailId): base(x => x.OrderDetailId == orderDetailId) 
    {
        Includes.Add(x=> x.Product);
        Includes.Add(x=> x.Order);
        
    }
}