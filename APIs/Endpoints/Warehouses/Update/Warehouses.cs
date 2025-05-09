using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Warehouse;

namespace APIs.Endpoints.Warehouses.Update;


public class Warehouses(ServiceFactory<WarehouseOperationsContract,WarehouseContract> serviceFactory) : SharedApisController
{
    private readonly ServiceFactory<WarehouseOperationsContract, WarehouseContract> _serviceFactory = serviceFactory;


    [HttpPut(Routes.WarehouseRoutes.Update)]
    public async Task<ActionResult> Endpoint([FromRoute] Guid warehouseId, WarehouseOperationsContract request)
    {

        var services = _serviceFactory.BuildWarehouseServices();
        
        await services.Update(warehouseId, request);
        return Ok("Warehouse updated");
    }
}