using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Order;

namespace APIs.Endpoints.Orders.Read.List;

public class Orders(ServiceFactory<OrderOperationsContract, OrderContract> serviceFactory)
    : SharedApisController
{
    private readonly ServiceFactory<OrderOperationsContract, OrderContract> _serviceFactory = serviceFactory;

    [HttpGet(Routes.OrderRoutes.BaseUrl)]
    public async Task<IReadOnlyList<OrderContract>> Endpoint()
    {

        var services = _serviceFactory.BuildOrderServices();

        var result = await services.Read();

        return (result);
    }
}