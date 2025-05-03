using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.VariantDimension;

namespace APIs.Endpoints.VariantDimensions.Delete;

public class VariantDimensions( ServiceFactory<VariantDimensionOperationsContract, VariantDimensionContract> serviceFactory ) : SharedApisController
{
    private readonly ServiceFactory<VariantDimensionOperationsContract, VariantDimensionContract> _serviceFactory = serviceFactory;
    [HttpDelete(Routes.VariantDimensionRoutes.Delete)]
    public async Task<ActionResult> Delete([FromRoute] Guid productId ,[FromRoute] Guid variantTypeId)
    {
        var services = _serviceFactory.BuildVariantDimensionServices();
        
        await services.Delete((productId, variantTypeId));

        return Ok("The operation was successful");
    }

}