using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Product;

namespace APIs.Endpoints.Products.Read.MasterProducts.List;

public class Products(ServiceFactory<ProductOperationsContract,ProductContract> serviceFactory) : SharedApisController
{
    
    private readonly ServiceFactory<ProductOperationsContract, ProductContract> _serviceFactory = serviceFactory;

    [HttpGet(Routes.ProductRoutes.ReadByMasterProductId)]
    public async Task<IReadOnlyList<ProductContract>> Endpoint(Guid masterProductId)
    {
        var services = _serviceFactory.BuildProductServices();
        var data = await services.ReadByParentId(masterProductId);
        
        return data;
    }
}