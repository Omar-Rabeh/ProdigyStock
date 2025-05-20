using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.OrderDetail;

namespace APIs.Endpoints.OrderDetails.Update;

public class OrderDetails(ServiceFactory<OrderDetailOperationsContract, OrderDetailContract> serviceFactory)
    : SharedApisController
{
    private readonly ServiceFactory<OrderDetailOperationsContract, OrderDetailContract> _serviceFactory = serviceFactory;


    [HttpPut(Routes.OrderDetailRoutes.Update)]
    public async Task<ActionResult> Endpoint([FromRoute]Guid orderDetailId,[FromBody]OrderDetailOperationsContract orderDetail )
    {
        var services = _serviceFactory.BuildOrderDetailServices();
        await services.Update(orderDetailId,orderDetail);

        return Ok("Order detail updated");
    }
}

