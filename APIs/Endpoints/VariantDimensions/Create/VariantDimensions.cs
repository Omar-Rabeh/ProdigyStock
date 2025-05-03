using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Category;
using Shared.Contracts.VariantDimension;

namespace APIs.Endpoints.VariantDimensions.Create;

public class VariantDimensions( ServiceFactory<VariantDimensionOperationsContract, VariantDimensionContract> serviceFactory ) : SharedApisController
{
    private readonly ServiceFactory<VariantDimensionOperationsContract, VariantDimensionContract> _serviceFactory = serviceFactory;
    [HttpPost(Routes.VariantDimensionRoutes.BaseUrl)]
    public async Task<VariantDimensionOperationsContract> Create([FromBody] VariantDimensionOperationsContract parms)
    {
        var services = _serviceFactory.BuildVariantDimensionServices();
        
        var  result = await services.Create(parms);

        return result;

    }

}