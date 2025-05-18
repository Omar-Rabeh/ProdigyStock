using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.OrderDetail;

namespace APIs.Endpoints.OrderDetails.Create;

public class OrderDetails(ServiceFactory<OrderDetailOperationsContract, OrderDetailContract> serviceFactory)
    : SharedApisController
{
    private readonly ServiceFactory<OrderDetailOperationsContract, OrderDetailContract> _serviceFactory = serviceFactory;


    [HttpPost(Routes.OrderDetailRoutes.BaseUrl)]
    public async Task<OrderDetailOperationsContract> Endpoint([FromBody] OrderDetailOperationsContract parm)
    {

        var services = _serviceFactory.BuildOrderDetailServices();

        var result = await services.Create(parm);

        return result;
    }
}