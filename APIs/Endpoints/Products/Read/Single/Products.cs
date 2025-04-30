using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Product;

namespace APIs.Endpoints.Products.Read.Single;

public class Products(ServiceFactory<ProductOperationsContract,ProductContract> serviceFactory) : SharedApisController
{
    
    private readonly ServiceFactory<ProductOperationsContract, ProductContract> _serviceFactory = serviceFactory;

    [HttpGet(Routes.ProductRoutes.ReadById)]
    public async Task<ActionResult<ProductContract>> Endpoint([FromRoute] Guid productId)
    {
        var services = _serviceFactory.BuildProductServices();
        var data = await services.ReadById(productId);
        
        return data;
    }
}