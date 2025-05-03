using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.VariantDimension;

namespace APIs.Endpoints.VariantDimensions.Update;

public class VariantDimensions( ServiceFactory<VariantDimensionOperationsContract, VariantDimensionContract> serviceFactory ) : SharedApisController
{
    private readonly ServiceFactory<VariantDimensionOperationsContract, VariantDimensionContract> _serviceFactory = serviceFactory;
    [HttpPut(Routes.VariantDimensionRoutes.Update)]
    public async Task<ActionResult> Update([FromRoute] Guid productId ,[FromRoute] Guid variantTypeId, [FromBody] VariantDimensionOperationsContract parm)
    {
        var services = _serviceFactory.BuildVariantDimensionServices();
        
       await services.Update((productId, variantTypeId), parm);

       return Ok("The operation was successful");
    }

}