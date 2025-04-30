using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Product;

namespace APIs.Endpoints.Products.Read.MasterProducts.Single;

public class Products(ServiceFactory<ProductOperationsContract,ProductContract> serviceFactory) : SharedApisController
{
    private readonly ServiceFactory<ProductOperationsContract, ProductContract> _serviceFactory = serviceFactory;

    [HttpGet(Routes.ProductRoutes.ReadProductByMasterProductId)]
    public async Task<ProductContract> Endpoint([FromRoute] Guid productId ,[FromRoute] Guid masterProductId)
    {
        var services = _serviceFactory.BuildProductServices();
        var data = await services.ReadSingleByParentId(productId,masterProductId);
        
        return data;
    }
}