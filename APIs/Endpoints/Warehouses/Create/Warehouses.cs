using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Warehouse;

namespace APIs.Endpoints.Warehouses.Create;

public class Warehouses(ServiceFactory<WarehouseOperationsContract,WarehouseContract> serviceFactory) : SharedApisController
{
    private readonly ServiceFactory<WarehouseOperationsContract, WarehouseContract> _serviceFactory = serviceFactory;


    [HttpPost(Routes.WarehouseRoutes.BaseUrl)]
    public async Task<WarehouseOperationsContract> Endpoint([FromBody]WarehouseOperationsContract parm)
    {

        var services = _serviceFactory.BuildWarehouseServices();
        
        var result = await services.Create(parm);
        return result;
    }
}