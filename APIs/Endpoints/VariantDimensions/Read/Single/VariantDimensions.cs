using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.VariantDimension;

namespace APIs.Endpoints.VariantDimensions.Read.Single;


public class VariantDimensions( ServiceFactory<VariantDimensionOperationsContract, VariantDimensionContract> serviceFactory ) : SharedApisController
{
    private readonly ServiceFactory<VariantDimensionOperationsContract, VariantDimensionContract> _serviceFactory = serviceFactory;
    [HttpGet(Routes.VariantDimensionRoutes.ReadById)]
    public async Task<VariantDimensionContract> Read(Guid productId , Guid variantTypeId)
    {
        var services = _serviceFactory.BuildVariantDimensionServices();
        
        var  result = await services.ReadById((productId, variantTypeId));

        return result;

    }

}