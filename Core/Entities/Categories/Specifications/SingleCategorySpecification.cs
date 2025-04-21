using Core.Specifications;

namespace Core.Entities.Categories.Specifications;

public class SingleCategorySpecification(Guid id) : Specification<Category>(x => x.CategoryId == id);
