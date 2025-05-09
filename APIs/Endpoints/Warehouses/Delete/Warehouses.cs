using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Warehouse;

namespace APIs.Endpoints.Warehouses.Delete;


public class Warehouses(ServiceFactory<WarehouseOperationsContract,WarehouseContract> serviceFactory) : SharedApisController
{
    private readonly ServiceFactory<WarehouseOperationsContract, WarehouseContract> _serviceFactory = serviceFactory;


    [HttpDelete(Routes.WarehouseRoutes.Delete)]
    public async Task<ActionResult> Endpoint(Guid warehouseId)
    {

        var services = _serviceFactory.BuildWarehouseServices();
        
         await services.Delete(warehouseId);
        return Ok("Warehouse deleted");
    }
}