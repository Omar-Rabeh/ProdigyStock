using System.Net;
using Core.Entities.Categories;
using Core.Entities.Categories.Specifications;
using Core.Exceptions;
using Core.Interfaces.Factories;
using Core.Interfaces.Services;
using Infrastructure.Data;
using Services.Mapping;
using Shared.Contracts.Category;

namespace Services.ServiceImplementations.CategoryServices;

public class CategoryService<TRequest, TResponse>(IUnitOfWork<AppDbContext> unitOfWork) : IGenericServices<TRequest, TResponse,Guid>
{
    private readonly IUnitOfWork<AppDbContext> _unitOfWork = unitOfWork;

    public async ValueTask<TRequest> Create(TRequest contract)
    {
        var  dataContract = contract as CategoryOperationsContract
                            ?? throw new ResultException("Category Not Created",
                                $"the {nameof(CategoryOperationsContract)} Can't Be null is null",
                                400);
        
        var category = MapperHelper.ContractToDomain(dataContract);
        category.CategoryId = Guid.NewGuid();
        category.CreatedOn = DateTimeOffset.Now;
        
        await _unitOfWork.Repository<Category>().AddAsync(category);
        var result = await _unitOfWork.CompleteAsync();
        return result < 1 ? throw new ResultException("Mapper is not Created", "", 400)
            :contract;
        
    }

    public async ValueTask<IReadOnlyList<TResponse>> Read()
    {
        var spec = new CategoriesSpecification();
        
        var repository =  _unitOfWork.Repository<Category>();

        var data = await repository.GetAllAsync(spec);

        return data.Any() ? data.Select(MapperHelper.DomainToContract).ToList().AsReadOnly() as dynamic
            : new List<TResponse>().AsReadOnly();
    }

    public async ValueTask<TResponse> ReadById(Guid contractId)
    {
        var category = await GetCategoryById(contractId);
        var data = MapperHelper.DomainToContract(category);

        return data as dynamic;
    }

    public async ValueTask Update(Guid contractId, TRequest contract)
    {
        var category = await GetCategoryById(contractId);
        var operations = contract as CategoryOperationsContract;
        
        category.Name = operations!.Name;
        
        
        var categoryRepository =  _unitOfWork.Repository<Category>();
        categoryRepository.Update(category);
        var result = await _unitOfWork.CompleteAsync();

        if (result != 1)
            throw new ResultException("Mapper is not Updated", "", 400);
    }

    public async ValueTask Delete(Guid contractId)
    {
        var category = await GetCategoryById(contractId);
        var categoryRepository =  _unitOfWork.Repository<Category>();
        categoryRepository.Delete(category);
        var result = await _unitOfWork.CompleteAsync();
        
        if (result != 1)
            throw new ResultException("Category is not Deleted", "", 400);
    }
    
    private async  ValueTask<Category>  GetCategoryById(Guid categoryId)
    {
        var spec = new SingleCategorySpecification(categoryId);

        var category = await _unitOfWork.Repository<Category>().GetAsync(spec);
        
        if (category is null)
            throw new ResultException("can't get Category Id",$"Not Found category Id with {categoryId}",(int)HttpStatusCode.NotFound);
        
        return category;
    }
}