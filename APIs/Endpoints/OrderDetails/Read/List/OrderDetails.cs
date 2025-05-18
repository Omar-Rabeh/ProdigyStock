using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.OrderDetail;

namespace APIs.Endpoints.OrderDetails.Read.List;


public class OrderDetails(ServiceFactory<OrderDetailOperationsContract, OrderDetailContract> serviceFactory) : SharedApisController
{
    private readonly ServiceFactory<OrderDetailOperationsContract, OrderDetailContract> _serviceFactory = serviceFactory;

    [HttpGet(Routes.OrderDetailRoutes.BaseUrl)]
    public async Task<IReadOnlyList<OrderDetailContract>> Endpoint()
    {

        var services = _serviceFactory.BuildOrderDetailServices();

        var result = await services.Read();

        return result;
    }
}