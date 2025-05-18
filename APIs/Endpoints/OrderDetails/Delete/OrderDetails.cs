using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.OrderDetail;

namespace APIs.Endpoints.OrderDetails.Delete;

public class OrderDetails(ServiceFactory<OrderDetailOperationsContract, OrderDetailContract> serviceFactory)
    : SharedApisController
{
    private readonly ServiceFactory<OrderDetailOperationsContract, OrderDetailContract> _serviceFactory = serviceFactory;


    [HttpDelete(Routes.OrderDetailRoutes.Delete)]
    public async Task<ActionResult> Endpoint([FromRoute]Guid orderDetailId )
    {
        var services = _serviceFactory.BuildOrderDetailServices();
         await services.Delete(orderDetailId);

        return Ok("Order detail deleted");
    }
}