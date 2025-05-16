using Core.Entities.Orders;
using Shared.Contracts.Order;

namespace Services.Mapping;

public partial class MapperHelper
{
    public static Order ContractToDomain(OrderOperationsContract contract)
        => new Order()
        {
             CustomerId = contract.CustomerId,
        };

    public static OrderContract DomainToContract(Order order)
        => new OrderContract()
        {
            OrderId     = order.OrderId,
            CustomerId  = order.CustomerId,
            TotalAmount = order.TotalAmount,
            Status      = order.OrderStatus.ToString(),
        };


    public static void UpdateOrder(Order order, OrderOperationsContract contract)
    {
        order.CustomerId  = contract.CustomerId;
    }
}