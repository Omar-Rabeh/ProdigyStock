using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Inventory;

namespace APIs.Endpoints.Inventories.Read.All;

public class Inventories(ServiceFactory<InventoryOperationsContract, InventoryContract> serviceFactory)
    : SharedApisController
{
    private readonly ServiceFactory<InventoryOperationsContract, InventoryContract> _serviceFactory = serviceFactory;


    [HttpGet(Routes.InventoryRoutes.BaseUrl)]
    public async Task<IReadOnlyList<InventoryContract>> Endpoint()
    {

        var services = _serviceFactory.BuildInventoryServices();

        var result = await services.Read();

        return (result);
    }
}