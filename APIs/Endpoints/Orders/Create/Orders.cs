using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Order;

namespace APIs.Endpoints.Orders.Create;

public class Orders(ServiceFactory<OrderOperationsContract, OrderContract> serviceFactory)
    : SharedApisController
{
    private readonly ServiceFactory<OrderOperationsContract, OrderContract> _serviceFactory = serviceFactory;


    [HttpPost(Routes.OrderRoutes.BaseUrl)]
    public async Task<OrderOperationsContract> Endpoint([FromBody] OrderOperationsContract parm)
    {

        var services = _serviceFactory.BuildOrderServices();

        var result = await services.Create(parm);

        return (result);
    }
}