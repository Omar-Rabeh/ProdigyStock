using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.MasterProduct;

namespace APIs.Endpoints.MasterProducts.Read.ByCategory;

public class MasterProducts(ServiceFactory<MasterProductOperationsContract, MasterProductContract> service) : SharedApisController
{
    private readonly ServiceFactory<MasterProductOperationsContract, MasterProductContract> _serviceFactory = service;

    [HttpGet(Routes.MasterProductRoutes.ReadByCategoryId)]
    public async Task<IReadOnlyList<MasterProductContract>> Get(Guid categoryId)
    {
        var services = _serviceFactory.BuildMasterProductServices();

        var data = await services.ReadByParentId(categoryId);
        return data;
    }
}