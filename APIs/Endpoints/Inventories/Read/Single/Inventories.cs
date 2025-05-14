using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Inventory;

namespace APIs.Endpoints.Inventories.Read.Single;

public class Inventories(ServiceFactory<InventoryOperationsContract, InventoryContract> serviceFactory)
    : SharedApisController
{
    private readonly ServiceFactory<InventoryOperationsContract, InventoryContract> _serviceFactory = serviceFactory;


    [HttpGet(Routes.InventoryRoutes.ReadById)]
    public async Task<InventoryContract> Endpoint([FromRoute] Guid inventoryId)
    {

        var services = _serviceFactory.BuildInventoryServices();

        var result = await services.ReadById(inventoryId);

        return (result);
    }
}