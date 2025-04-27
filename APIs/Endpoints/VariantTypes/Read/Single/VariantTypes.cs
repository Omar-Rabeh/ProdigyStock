using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.VariantType;

namespace APIs.Endpoints.VariantTypes.Read.Single;

public class VariantTypes(ServiceFactory<VariantTypeOperationsContract, VariantTypeContract> serviceFactory) : SharedApisController
{
    private readonly ServiceFactory<VariantTypeOperationsContract, VariantTypeContract> _serviceFactory =serviceFactory;

    [HttpGet(Routes.VariantTypeRoutes.ReadById)]
    public async Task<ActionResult<VariantTypeContract>> GetById(Guid variantTypeId)
    {
        var service = _serviceFactory.BuildVariantTypeServices();
        var data = await service.ReadById(variantTypeId);
        
        return Ok(data);
    }
}