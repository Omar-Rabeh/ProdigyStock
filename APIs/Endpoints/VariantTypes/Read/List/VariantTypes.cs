using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.VariantType;

namespace APIs.Endpoints.VariantTypes.Read.List;

public class VariantTypes(ServiceFactory<VariantTypeOperationsContract, VariantTypeContract> serviceFactory) : SharedApisController
{
    private readonly ServiceFactory<VariantTypeOperationsContract, VariantTypeContract> _serviceFactory =serviceFactory;

    [HttpGet(Routes.VariantTypeRoutes.BaseUrl)]
    public async Task<ActionResult<IReadOnlyList<VariantTypeContract>>> GetAll()
    {
        var service = _serviceFactory.BuildVariantTypeServices();
        var data = await service.Read();
        
        return Ok(data);
    }
}