using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Product;

namespace APIs.Endpoints.Products.Read.List;

public class Products(ServiceFactory<ProductOperationsContract,ProductContract> serviceFactory) : SharedApisController
{
    
    private readonly ServiceFactory<ProductOperationsContract, ProductContract> _serviceFactory = serviceFactory;

    [HttpGet(Routes.ProductRoutes.BaseUrl)]
    public async Task<IReadOnlyList<ProductContract>> Create()
    {
        var services = _serviceFactory.BuildProductServices();
        var data = await services.Read();
        
        return data;
    }
}