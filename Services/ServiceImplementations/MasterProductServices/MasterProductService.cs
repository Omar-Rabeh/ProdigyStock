using System.Linq.Expressions;
using System.Net;
using Core.Entities.Categories;
using Core.Entities.Categories.Specifications;
using Core.Entities.MasterProducts;
using Core.Entities.MasterProducts.Specifications;
using Core.Exceptions;
using Core.Interfaces.Factories;
using Core.Interfaces.Services;
using Core.Interfaces.Specifications;
using Infrastructure.Data;
using Services.Mapping;
using Shared.Contracts.MasterProduct;

namespace Services.ServiceImplementations.MasterProductServices;

public class MasterProductService<TRequest,TResponse>(IUnitOfWork<AppDbContext> unitOfWork) : IReadGenericServices<TRequest, TResponse,Guid ,Guid>
{
    private readonly IUnitOfWork<AppDbContext> _unitOfWork = unitOfWork;
    public async ValueTask<TRequest> Create(TRequest contract)
    {
        var operations = contract as MasterProductOperationsContract;
        
        var category = await GetCategorytById(new SingleCategorySpecification(operations.CategoryId));
        
        var master = MapperHelper.ContractToDomain(operations);
        master.MasterProductId = Guid.NewGuid();
        
        master.Category = category;
        
        var masterRepository  = _unitOfWork.Repository<MasterProduct>();

        await masterRepository.AddAsync(master);

       var result = await _unitOfWork.CompleteAsync();


        return result > 0 ? operations as dynamic:
            throw new ResultException("Error during Create","the master Product Not Created",(int)HttpStatusCode.InternalServerError);
    }

    public async ValueTask<IReadOnlyList<TResponse>> Read()
    {
        
        var masterRepository  = _unitOfWork.Repository<MasterProduct>();
        var masterProducts = await masterRepository.GetAllAsync(new MasterProductsSpecifications());
        
        return masterProducts.Any() ?  masterProducts.Select(MapperHelper.DomainToContract).ToList().AsReadOnly() as dynamic
                :new List<TResponse>().AsReadOnly();

    }

    public async ValueTask<TResponse> ReadById(Guid contractId)
    {
        var master = await GetMasterProductById(contractId);
        
        var data = MapperHelper.DomainToContract(master);

        return data as dynamic;
    }

    public async ValueTask Update(Guid contractId, TRequest contract)
    {
        var operations = contract as MasterProductOperationsContract;
        var master = await GetMasterProductById(contractId);
        master.Name = operations.Name;
        _unitOfWork.Repository<MasterProduct>().Update(master);
        var result = await _unitOfWork.CompleteAsync();
        
        if (result < 0)
            throw new ResultException("Error during Update","can't Update that master product",(int)HttpStatusCode.InternalServerError);
    }

    public async ValueTask Delete(Guid contractId)
    {
        var master = await GetMasterProductById(contractId);
        _unitOfWork.Repository<MasterProduct>().Delete(master);
        var result = await _unitOfWork.CompleteAsync();
        
        if (result < 0)
            throw new ResultException("Error during Delete","can't Delete that master product",(int)HttpStatusCode.InternalServerError);
    }

    public async ValueTask<IReadOnlyList<TResponse>> ReadByParentId(Guid parentContractId)
    {
        var category = await GetCategorytById(new SingleCategorySpecification(parentContractId,
            [x => x.MasterProducts]));
        
        var data = category.MasterProducts.Select(MapperHelper.DomainToContract).ToList().AsReadOnly();
        
        return data.Any() ? data : new List<TResponse>().AsReadOnly() as dynamic;
    }

    public async ValueTask<TResponse> ReadSingleByParentId(Guid contractId, Guid parentContractId)
    {
        var category = await GetCategorytById(new SingleCategorySpecification(parentContractId,[
            x => x.MasterProducts.Where(p => p.MasterProductId == contractId)]));
        
        var data = category.MasterProducts.Select(MapperHelper.DomainToContract).FirstOrDefault() 
            ?? throw new ResultException("Error during get Master Product",$"Not found master product with id {contractId}",(int)HttpStatusCode.InternalServerError);
        
        
        return data as dynamic;
    }

    public async ValueTask UpdateParentId(Guid contractId, Guid parentContractId)
    {
        var master = await GetMasterProductById(contractId);
        var category = await GetCategorytById(new SingleCategorySpecification(parentContractId));
        
        master.Category = category;
        _unitOfWork.Repository<MasterProduct>().Update(master);
        var result = await _unitOfWork.CompleteAsync();
        
        if (result < 0)
            throw new ResultException("Master Product Not Updated","Master Product Not Updated",(int)HttpStatusCode.InternalServerError);
        
    }
    
    
    private async  ValueTask<MasterProduct>  GetMasterProductById(Guid masterProductId)
    {
        var spec = new SingleMasterProductSpecifications(masterProductId);

        var masterProduct = await _unitOfWork.Repository<MasterProduct>().GetAsync(spec);
        
        if (masterProduct is null)
            throw new ResultException("can't get Master",$"Not Found Master Product with Id : {masterProductId}",(int)HttpStatusCode.NotFound);
        
        return masterProduct;
    } 
    
    private async  ValueTask<Category>  GetCategorytById(SingleCategorySpecification specification /*Guid id , bool withMasterProducts = false */)
    {
      // var categorySpecification = !withMasterProducts ?  new SingleCategorySpecification(id) 
       //        :new SingleCategorySpecification(id, [x => x.MasterProducts]);


        var category = await _unitOfWork.Repository<Category>().GetAsync(specification);
        
        if (category is null)
            throw new ResultException("can't get category",$"Not Found category with Id : ",(int)HttpStatusCode.NotFound);
        
        return category;
    } 
    
}