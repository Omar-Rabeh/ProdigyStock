using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Inventory;

namespace APIs.Endpoints.Inventories.Create;

public class Inventories(ServiceFactory<InventoryOperationsContract, InventoryContract> serviceFactory)
    : SharedApisController
{
    private readonly ServiceFactory<InventoryOperationsContract, InventoryContract> _serviceFactory = serviceFactory;


    [HttpPost(Routes.InventoryRoutes.BaseUrl)]
    public async Task<InventoryOperationsContract> Endpoint([FromBody] InventoryOperationsContract parm)
    {

        var services = _serviceFactory.BuildInventoryServices();

        var result = await services.Create(parm);

        return (result);
    }
}