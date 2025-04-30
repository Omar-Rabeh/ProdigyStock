using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Product;

namespace APIs.Endpoints.Products.Delete;

public class Products(ServiceFactory<ProductOperationsContract,ProductContract> serviceFactory) : SharedApisController
{
    
    private readonly ServiceFactory<ProductOperationsContract, ProductContract> _serviceFactory = serviceFactory;

    [HttpDelete(Routes.ProductRoutes.Delete)]
    public async Task<ActionResult> Endpoint([FromRoute] Guid productId)
    {
        var services = _serviceFactory.BuildProductServices();
        await services.Delete(productId);
        
        return Ok("The product was Deleted");
    }
}