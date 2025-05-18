using Core.Entities.OrderDetails;
using Shared.Contracts.OrderDetail;

namespace Services.Mapping;

public partial class MapperHelper
{
    public static OrderDetail ContractToDomain(OrderDetailOperationsContract contract)
     => new OrderDetail()
     {
        Quantity     = contract.Quantity,
        UnitPrice    = contract.UnitPrice,
        TotalPrice   = contract.TotalPrice
     };
    
    
    public static OrderDetailContract DomainToContract( OrderDetail  contract)
        => new OrderDetailContract()
        {
            OrderDetailId = contract.OrderDetailId,
            OrderId      = contract.Order.OrderId,
            ProductId    = contract.Product.ProductId,
            Quantity     = contract.Quantity,
            UnitPrice    = contract.UnitPrice,
            TotalPrice   = contract.TotalPrice
        };
    
    
    public static void UpdateOrderDetails( OrderDetail  orderDetail,OrderDetailOperationsContract parm  )
    {
           orderDetail.Quantity   = parm.Quantity;
           orderDetail.UnitPrice  = parm.UnitPrice;
           orderDetail.TotalPrice = parm.TotalPrice;
    }
}