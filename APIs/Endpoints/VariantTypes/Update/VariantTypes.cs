using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.VariantType;

namespace APIs.Endpoints.VariantTypes.Update;

public class VariantTypes(ServiceFactory<VariantTypeOperationsContract, VariantTypeContract> serviceFactory) : SharedApisController
{
    private readonly ServiceFactory<VariantTypeOperationsContract, VariantTypeContract> _serviceFactory =serviceFactory;

    [HttpPut(Routes.VariantTypeRoutes.Update)]
    public async Task<ActionResult<VariantTypeContract>> GetById([FromRoute]Guid variantTypeId,[FromBody] VariantTypeOperationsContract request)
    {
        var service = _serviceFactory.BuildVariantTypeServices();
        await service.Update(variantTypeId, request);
        
        return Ok("the  variant type is updated");
    }
}