using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Order;

namespace APIs.Endpoints.Orders.Delete;

public class Orders(ServiceFactory<OrderOperationsContract, OrderContract> serviceFactory)
    : SharedApisController
{
    private readonly ServiceFactory<OrderOperationsContract, OrderContract> _serviceFactory = serviceFactory;

    [HttpDelete(Routes.OrderRoutes.Delete)]
    public async Task<ActionResult> Endpoint(Guid orderId)
    {
        var services = _serviceFactory.BuildOrderServices();

        await services.Delete(orderId);

        return Ok("Order successfully deleted");
    }
}