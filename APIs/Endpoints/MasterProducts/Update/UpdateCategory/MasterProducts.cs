using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.MasterProduct;

namespace APIs.Endpoints.MasterProducts.Update.UpdateCategory;

public class MasterProducts(ServiceFactory<MasterProductOperationsContract, MasterProductContract> service) : SharedApisController
{
    private readonly ServiceFactory<MasterProductOperationsContract, MasterProductContract> _serviceFactory = service;

    [HttpPut(Routes.MasterProductRoutes.UpdateProductCategoryId)]
    public async Task<ActionResult> UpdateCategoryId([FromRoute] Guid masterProductId,[FromBody] Guid categoryId)
    {
        var services = _serviceFactory.BuildMasterProductServices();

        await services.UpdateParentId(masterProductId,categoryId);
        return Ok("The master product has been Updated");
    }
}