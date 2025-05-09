using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Warehouse;

namespace APIs.Endpoints.Warehouses.Read.Single;

public class Warehouses(ServiceFactory<WarehouseOperationsContract,WarehouseContract> serviceFactory) : SharedApisController
{
    private readonly ServiceFactory<WarehouseOperationsContract, WarehouseContract> _serviceFactory = serviceFactory;


    [HttpGet(Routes.WarehouseRoutes.ReadById)]
    public async Task<WarehouseContract> Endpoint(Guid warehouseId)
    {

        var services = _serviceFactory.BuildWarehouseServices();
        
        var result = await services.ReadById(warehouseId);
        return result;
    }
}