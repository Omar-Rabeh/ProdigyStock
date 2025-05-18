using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.OrderDetail;

namespace APIs.Endpoints.OrderDetails.Read.Single;

public class OrderDetails(ServiceFactory<OrderDetailOperationsContract, OrderDetailContract> serviceFactory)
    : SharedApisController
{
    private readonly ServiceFactory<OrderDetailOperationsContract, OrderDetailContract> _serviceFactory = serviceFactory;


    [HttpGet(Routes.OrderDetailRoutes.ReadById)]
    public async Task<OrderDetailContract> Endpoint(Guid orderDetailId )
    {

        var services = _serviceFactory.BuildOrderDetailServices();
        var result = await services.ReadById(orderDetailId);

        return result;
    }
}