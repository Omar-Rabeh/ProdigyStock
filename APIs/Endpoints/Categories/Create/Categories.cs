using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Category;

namespace APIs.Endpoints.Categories.Create;

public class Categories( ServiceFactory<CategoryOperationsContract, CategoryContract> serviceFactory ) : SharedApisController
{
    private readonly ServiceFactory<CategoryOperationsContract, CategoryContract> _serviceFactory = serviceFactory;
    [HttpPost(Routes.CategoriesRoutes.BaseUrl)]
    public async Task<string> Create([FromBody] CategoryOperationsContract parms)
    {
        var categoryServices = _serviceFactory.BuildCategoryServices();
        
        var  result = await categoryServices.Create(parms);
        
        return result.Name;
        

    }

}