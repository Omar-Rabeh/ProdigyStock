using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.MasterProduct;

namespace APIs.Endpoints.MasterProducts.Delete;

public class MasterProducts(ServiceFactory<MasterProductOperationsContract, MasterProductContract> service) : SharedApisController
{
    private readonly ServiceFactory<MasterProductOperationsContract, MasterProductContract> _serviceFactory = service;

    [HttpDelete(Routes.MasterProductRoutes.Delete)]
    public async Task<ActionResult> Delete( Guid masterProductId)
    {
        var services = _serviceFactory.BuildMasterProductServices();

         await services.Delete(masterProductId);
        return Ok("The master product has been deleted");
    }
}