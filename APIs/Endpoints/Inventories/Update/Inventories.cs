using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Inventory;

namespace APIs.Endpoints.Inventories.Update;


public class Inventories(ServiceFactory<InventoryOperationsContract, InventoryContract> serviceFactory)
    : SharedApisController
{
    private readonly ServiceFactory<InventoryOperationsContract, InventoryContract> _serviceFactory = serviceFactory;


    [HttpPut(Routes.InventoryRoutes.Update)]
    public async Task<ActionResult> Endpoint([FromRoute] Guid inventoryId,[FromBody]InventoryOperationsContract request)
    {

        var services = _serviceFactory.BuildInventoryServices();

        await services.Update(inventoryId,request);

        return Ok("Updated");
    }
}