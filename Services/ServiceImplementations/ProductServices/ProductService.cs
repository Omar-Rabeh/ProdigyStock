using System.Net;
using Core.Entities.Categories.Specifications;
using Core.Entities.MasterProducts;
using Core.Entities.MasterProducts.Specifications;
using Core.Entities.Products;
using Core.Entities.Products.Specifications;
using Core.Exceptions;
using Core.Interfaces.Factories;
using Core.Interfaces.Services;
using Infrastructure.Data;
using Services.Mapping;
using Shared.Contracts.Product;

namespace Services.ServiceImplementations.ProductServices;

public class ProductService<TRequest,TResponse>(IUnitOfWork<AppDbContext> unitOfWork) : IReadGenericServices<TRequest, TResponse,Guid ,Guid>
{
    private readonly IUnitOfWork<AppDbContext> _unitOfWork = unitOfWork;
    public async ValueTask<TRequest> Create(TRequest contract)
    {
        var operations = contract as ProductOperationsContract;
        
        var masterProduct = await GetMasterProductById(new SingleMasterProductSpecifications(operations!.MasterProductId));
        
        var product = MapperHelper.ContractToDomain(operations);
        
        product.MasterProduct = masterProduct;
        
        var repository  = _unitOfWork.Repository<Product>();

        await repository.AddAsync(product);

       var result = await _unitOfWork.CompleteAsync();


        return result > 0 ? operations as dynamic:
            throw new ResultException("Error during Create","the Product Not Created",(int)HttpStatusCode.InternalServerError);
    }

    public async ValueTask<IReadOnlyList<TResponse>> Read()
    {
        var productRepository  = _unitOfWork.Repository<Product>();
        var products = await productRepository.GetAllAsync(new ProductsSpecifications([x => x.MasterProduct]));
        
        return products.Any() ?  products.Select(MapperHelper.DomainToContract).ToList().AsReadOnly() as dynamic
                              :new List<TResponse>().AsReadOnly();
    }

    public async ValueTask<TResponse> ReadById(Guid contractId)
    {
        var product = await GetProductById(contractId);
        
        var data = MapperHelper.DomainToContract(product);

        return data as dynamic;
    }

    public async ValueTask Update(Guid contractId, TRequest contract)
    {
        var operations = contract as ProductOperationsContract;
        var product = await GetProductById(contractId);
        
        MapperHelper.UpdateProduct(product, operations!);
        
        _unitOfWork.Repository<Product>().Update(product);
        var result = await _unitOfWork.CompleteAsync();
        
        if (result < 0)
            throw new ResultException("Error during Update","can't Update that product",(int)HttpStatusCode.InternalServerError);
    }

    public async ValueTask Delete(Guid contractId)
    {
        var product = await GetProductById(contractId);
        _unitOfWork.Repository<Product>().Delete(product);
        var result = await _unitOfWork.CompleteAsync();
        
        if (result < 0)
            throw new ResultException("Error during Delete","can't Delete that product",(int)HttpStatusCode.InternalServerError);
    }

    public async ValueTask<IReadOnlyList<TResponse>> ReadByParentId(Guid parentContractId)
    {
        var master = await GetMasterProductById(new SingleMasterProductSpecifications(parentContractId,
            [x => x.Products]));
        
        var data = master.Products.Select(MapperHelper.DomainToContract).ToList().AsReadOnly();
        
        return data.Any() ? data : new List<TResponse>().AsReadOnly() as dynamic;
    }

    public async ValueTask<TResponse> ReadSingleByParentId(Guid contractId, Guid parentContractId)
    {
        var master = await GetMasterProductById(new SingleMasterProductSpecifications(parentContractId,[
            x => x.Products.Where(y => y.ProductId == contractId)]));
        
        var data = master.Products.Select(MapperHelper.DomainToContract).FirstOrDefault() 
                   ?? throw new ResultException("Error during get Product",$"Not found  product with id {contractId}",(int)HttpStatusCode.InternalServerError);
        
        
        return data as dynamic;
    }

    public async ValueTask UpdateParentId(Guid contractId, Guid parentContractId)
    {
        var product = await GetProductById(contractId);
        
        var master = await GetMasterProductById(new SingleMasterProductSpecifications(parentContractId));
        
        product.MasterProduct = master;
        
        _unitOfWork.Repository<Product>().Update(product);
        var result = await _unitOfWork.CompleteAsync();
        
        if (result < 0)
            throw new ResultException("Product Not Updated","Product Not Updated",(int)HttpStatusCode.InternalServerError);
        
    }
    
    
    private async  ValueTask<Product>  GetProductById(Guid productId)
    {
        var spec = new SingleProductSpecifications(productId);

        var masterProduct = await _unitOfWork.Repository<Product>().GetAsync(spec);
        
        if (masterProduct is null)
            throw new ResultException("Not Found",$"Not Found  Product with Id : {productId}",(int)HttpStatusCode.NotFound);
        
        return masterProduct;
    } 
    
    private async  ValueTask<MasterProduct>  GetMasterProductById(SingleMasterProductSpecifications specification /*Guid id , bool withMasterProducts = false */)
    {
        var master = await _unitOfWork.Repository<MasterProduct>().GetAsync(specification);
        
        if (master is null)
            throw new ResultException("can't get Master Product",$"Not Found Master Product  ",(int)HttpStatusCode.NotFound);
        
        return master;
    } 
    
}