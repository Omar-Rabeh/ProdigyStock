using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Product;

namespace APIs.Endpoints.Products.Update;
public class Products(ServiceFactory<ProductOperationsContract,ProductContract> serviceFactory) : SharedApisController
{
    
    private readonly ServiceFactory<ProductOperationsContract, ProductContract> _serviceFactory = serviceFactory;

    [HttpPut(Routes.ProductRoutes.Update)]
    public async Task<ActionResult> Endpoint([FromRoute] Guid productId,[FromBody]ProductOperationsContract parms)
    {
        var services = _serviceFactory.BuildProductServices();
         await services.Update(productId, parms);
        
        return Ok("The product was updated");
    }
}