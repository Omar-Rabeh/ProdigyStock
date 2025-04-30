using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Product;

namespace APIs.Endpoints.Products.Update.MasterProduct;

public class Products(ServiceFactory<ProductOperationsContract,ProductContract> serviceFactory) : SharedApisController
{
    
    private readonly ServiceFactory<ProductOperationsContract, ProductContract> _serviceFactory = serviceFactory;

    [HttpPut(Routes.ProductRoutes.UpdateProductMasterProductId)]
    public async Task<ActionResult> Endpoint([FromRoute] Guid productId ,[FromBody] Guid masterProductId)
    {
        var services = _serviceFactory.BuildProductServices();
        await services.UpdateParentId(productId, masterProductId);
        
        return Ok("The product was updated");
    }
}