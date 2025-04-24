using Core.Entities.Categories;
using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Category;

namespace APIs.Endpoints.Categories.Read.Single;

public class Categories(ServiceFactory<CategoryOperationsContract,CategoryContract> serviceFactory) :SharedApisController
{
    private readonly ServiceFactory<CategoryOperationsContract, CategoryContract> _serviceFactory =serviceFactory;
    [HttpGet(Routes.CategoriesRoutes.ReadById)]
    public async Task<CategoryContract> Get([FromRoute] Guid categoryId)
    {
        var services = _serviceFactory.BuildCategoryServices();
        
        var category = await services.ReadById(categoryId);
        
        return category;
    }
}