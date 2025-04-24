using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Category;

namespace APIs.Endpoints.Categories.Read.List;

public class Categories(ServiceFactory<CategoryOperationsContract, CategoryContract> serviceFactory) : SharedApisController
{
    private readonly ServiceFactory<CategoryOperationsContract, CategoryContract> _serviceFactory =serviceFactory;

    [HttpGet(Routes.CategoriesRoutes.BaseUrl)]
    public async Task<ActionResult<IReadOnlyList<CategoryContract>>> GetAllCategories()
    {
        var service = _serviceFactory.BuildCategoryServices();
        var data = await service.Read();
        
        return Ok(data);
    }
}