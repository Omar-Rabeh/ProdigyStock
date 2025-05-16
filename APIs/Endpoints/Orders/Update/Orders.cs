using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Order;

namespace APIs.Endpoints.Orders.Update;

public class Orders(ServiceFactory<OrderOperationsContract, OrderContract> serviceFactory)
    : SharedApisController
{
    private readonly ServiceFactory<OrderOperationsContract, OrderContract> _serviceFactory = serviceFactory;

    [HttpPut(Routes.OrderRoutes.Update)]
    public async Task<ActionResult> Endpoint([FromRoute]Guid orderId ,[FromBody] OrderOperationsContract request )
    {
        var services = _serviceFactory.BuildOrderServices();

         await services.Update(orderId, request);

        return Ok("the Order is updated");
    }
}