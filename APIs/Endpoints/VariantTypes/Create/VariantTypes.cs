using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.VariantType;

namespace APIs.Endpoints.VariantTypes.Create;


public class VariantTypes( ServiceFactory<VariantTypeOperationsContract, VariantTypeContract> serviceFactory ) : SharedApisController
{
    private readonly ServiceFactory<VariantTypeOperationsContract, VariantTypeContract> _serviceFactory = serviceFactory;
    [HttpPost(Routes.VariantTypeRoutes.BaseUrl)]
    public async Task<string> Create([FromBody] VariantTypeOperationsContract parms)
    {
        var services = _serviceFactory.BuildVariantTypeServices();
        
        var  result = await services.Create(parms);
        
        return result.Name;
        

    }

}