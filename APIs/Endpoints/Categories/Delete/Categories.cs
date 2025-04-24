using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Category;

namespace APIs.Endpoints.Categories.Delete;

public class Categories(ServiceFactory<CategoryOperationsContract,CategoryContract> serviceFactory) :SharedApisController
{
    private readonly ServiceFactory<CategoryOperationsContract, CategoryContract> _serviceFactory =serviceFactory;
    [HttpDelete(Routes.CategoriesRoutes.Delete)]
    public async Task<ActionResult> Delete([FromRoute] Guid categoryId)
    {
        var services = _serviceFactory.BuildCategoryServices();
        
         await services.Delete(categoryId);
        
        return Ok("The category has been deleted");
    }
}
