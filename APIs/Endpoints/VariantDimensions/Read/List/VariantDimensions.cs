using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.VariantDimension;

namespace APIs.Endpoints.VariantDimensions.Read.List;

public class VariantDimensions( ServiceFactory<VariantDimensionOperationsContract, VariantDimensionContract> serviceFactory ) : SharedApisController
{
    private readonly ServiceFactory<VariantDimensionOperationsContract, VariantDimensionContract> _serviceFactory = serviceFactory;
    [HttpGet(Routes.VariantDimensionRoutes.BaseUrl)]
    public async Task<IReadOnlyList<VariantDimensionContract>> Read()
    {
        var services = _serviceFactory.BuildVariantDimensionServices();
        
        var  result = await services.Read();

        return result;

    }

}