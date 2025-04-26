using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.MasterProduct;

namespace APIs.Endpoints.MasterProducts.Read.Single;

public class MasterProducts(ServiceFactory<MasterProductOperationsContract, MasterProductContract> service) : SharedApisController
{
    private readonly ServiceFactory<MasterProductOperationsContract, MasterProductContract> _serviceFactory = service;

    [HttpGet(Routes.MasterProductRoutes.ReadById)]
    public async Task<MasterProductContract> Get(Guid masterProductId )
    {
        var services = _serviceFactory.BuildMasterProductServices();

        var data = await services.ReadById(masterProductId);
        
        return data;
    }
}