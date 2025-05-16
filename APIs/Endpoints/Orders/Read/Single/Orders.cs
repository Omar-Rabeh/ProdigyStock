using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Order;

namespace APIs.Endpoints.Orders.Read.Single;

public class Orders(ServiceFactory<OrderOperationsContract, OrderContract> serviceFactory)
    : SharedApisController
{
    private readonly ServiceFactory<OrderOperationsContract, OrderContract> _serviceFactory = serviceFactory;

    [HttpGet(Routes.OrderRoutes.ReadById)]
    public async Task<OrderContract> Endpoint(Guid orderId)
    {
        var services = _serviceFactory.BuildOrderServices();

        var result = await services.ReadById(orderId);

        return result;
    }
}