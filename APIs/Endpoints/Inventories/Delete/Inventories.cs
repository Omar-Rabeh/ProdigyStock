using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Inventory;

namespace APIs.Endpoints.Inventories.Delete;

public class Inventories(ServiceFactory<InventoryOperationsContract, InventoryContract> serviceFactory)
    : SharedApisController
{
    private readonly ServiceFactory<InventoryOperationsContract, InventoryContract> _serviceFactory = serviceFactory;


    [HttpDelete(Routes.InventoryRoutes.Delete)]
    public async Task<ActionResult> Endpoint([FromRoute] Guid inventoryId)
    {

        var services = _serviceFactory.BuildInventoryServices();

        await services.Delete(inventoryId);

        return Ok("Deleted");
    }
}