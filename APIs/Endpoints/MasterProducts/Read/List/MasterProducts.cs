using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.MasterProduct;

namespace APIs.Endpoints.MasterProducts.Read.List;

public class MasterProducts(ServiceFactory<MasterProductOperationsContract, MasterProductContract> service) : SharedApisController
{
    private readonly ServiceFactory<MasterProductOperationsContract, MasterProductContract> _serviceFactory = service;

    [HttpGet(Routes.MasterProductRoutes.BaseUrl)]
    public async Task<IReadOnlyList<MasterProductContract>> Get()
    {
        var services = _serviceFactory.BuildMasterProductServices();

        var data = await services.Read();
        return data;
    }
}