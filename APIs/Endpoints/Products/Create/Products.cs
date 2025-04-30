using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.MasterProduct;
using Shared.Contracts.Product;

namespace APIs.Endpoints.Products.Create;

public class Products(ServiceFactory<ProductOperationsContract,ProductContract> serviceFactory) : SharedApisController
{
    
    private readonly ServiceFactory<ProductOperationsContract, ProductContract> _serviceFactory = serviceFactory;

    [HttpPost(Routes.ProductRoutes.BaseUrl)]
    public async Task<ProductOperationsContract> Create([FromBody]ProductOperationsContract parms)
    {
        var services = _serviceFactory.BuildProductServices();
        var data = await services.Create(parms);
        
        return data;
    }
}