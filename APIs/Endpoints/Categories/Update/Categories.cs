using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Category;

namespace APIs.Endpoints.Categories.Update;

public class Categories(ServiceFactory<CategoryOperationsContract, CategoryContract> serviceFactory) : SharedApisController
{
    private readonly ServiceFactory<CategoryOperationsContract, CategoryContract> _serviceFactory =serviceFactory;

    [HttpPut(Routes.CategoriesRoutes.Update)]
    public async Task<ActionResult<CategoryContract>> UpdateCategory([FromRoute]Guid categoryId,[FromBody] CategoryOperationsContract operations )
    {
        var service = _serviceFactory.BuildCategoryServices();
         await service.Update(categoryId, operations);
         return Ok("The category has been updated");
    }
}