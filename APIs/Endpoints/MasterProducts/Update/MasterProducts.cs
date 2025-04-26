using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.MasterProduct;

namespace APIs.Endpoints.MasterProducts.Update;

public class MasterProducts(ServiceFactory<MasterProductOperationsContract, MasterProductContract> service) : SharedApisController
{
    private readonly ServiceFactory<MasterProductOperationsContract, MasterProductContract> _serviceFactory = service;

    [HttpPut(Routes.MasterProductRoutes.Update)]
    public async Task<ActionResult> Update([FromRoute] Guid masterProductId,[FromBody] MasterProductOperationsContract masterProduct)
    {
        var services = _serviceFactory.BuildMasterProductServices();

        await services.Update(masterProductId,masterProduct);
        return Ok("The master product has been Updated");
    }
}