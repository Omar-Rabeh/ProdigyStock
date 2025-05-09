using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Warehouse;

namespace APIs.Endpoints.Warehouses.Read.List;

public class Warehouses(ServiceFactory<WarehouseOperationsContract,WarehouseContract> serviceFactory) : SharedApisController
{
    private readonly ServiceFactory<WarehouseOperationsContract, WarehouseContract> _serviceFactory = serviceFactory;


    [HttpGet(Routes.WarehouseRoutes.BaseUrl)]
    public async Task<IReadOnlyList<WarehouseContract>> Endpoint()
    {

        var services = _serviceFactory.BuildWarehouseServices();
        
        var result = await services.Read();
        return result;
    }
}