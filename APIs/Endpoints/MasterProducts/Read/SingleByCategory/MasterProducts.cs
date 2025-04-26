using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.MasterProduct;

namespace APIs.Endpoints.MasterProducts.Read.SingleByCategory;

public class MasterProducts(ServiceFactory<MasterProductOperationsContract, MasterProductContract> service) : SharedApisController
{
    private readonly ServiceFactory<MasterProductOperationsContract, MasterProductContract> _serviceFactory = service;

    [HttpGet(Routes.MasterProductRoutes.ReadSingleByCategoryId)]
    public async Task<MasterProductContract> Get(Guid categoryId, Guid masterProductId)
    {
        var services = _serviceFactory.BuildMasterProductServices();

        var data = await services.ReadSingleByParentId(masterProductId ,categoryId);
        return data;
    }
}