using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.VariantType;

namespace APIs.Endpoints.VariantTypes.Delete;

public class VariantTypes( ServiceFactory<VariantTypeOperationsContract, VariantTypeContract> serviceFactory ) : SharedApisController
{
    private readonly ServiceFactory<VariantTypeOperationsContract, VariantTypeContract> _serviceFactory = serviceFactory;
    [HttpDelete(Routes.VariantTypeRoutes.Delete)]
    public async Task<ActionResult> Delete(Guid variantTypeId)
    {
        var services = _serviceFactory.BuildVariantTypeServices();
        
         await services.Delete(variantTypeId);
        
        return Ok("Deleted");
        

    }

}