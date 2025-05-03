using Core.Interfaces.Factories;
using Core.Interfaces.Services;
using Services.ServiceImplementations.CategoryServices;
using Services.ServiceImplementations.CompanyServices;
using Services.ServiceImplementations.MasterProductServices;
using Services.ServiceImplementations.ProductServices;
using Services.ServiceImplementations.VariantDimensionServices;
using Services.ServiceImplementations.VariantTypeServices;
using Shared.Contracts.VariantDimension;

namespace Services.Factories;

public class ServiceFactory <TRequest, TResponse>(IUnitOfWork unitOfWork)
{
    private IUnitOfWork _unitOfWork = unitOfWork;
    
    public  IGenericServices<TRequest, TResponse,string> BuildCompanyServices()
        => new CompanyService<TRequest, TResponse>(_unitOfWork);
    
    public  IGenericServices<TRequest, TResponse,Guid> BuildCategoryServices()
        => new CategoryService<TRequest, TResponse>(_unitOfWork);
    
    public  IReadGenericServices<TRequest, TResponse,Guid,Guid> BuildMasterProductServices()
        => new MasterProductService<TRequest, TResponse>(_unitOfWork);
    
    public  IGenericServices<TRequest, TResponse,Guid> BuildVariantTypeServices()
        => new VariantTypeService<TRequest, TResponse>(_unitOfWork);
    
    public  IReadGenericServices<TRequest, TResponse,Guid,Guid> BuildProductServices()
        => new ProductService<TRequest, TResponse>(_unitOfWork);
    
    public  IGenericServices<VariantDimensionOperationsContract, VariantDimensionContract, (Guid ProductId, Guid VariantTypeId)> BuildVariantDimensionServices()
        => new VariantDimensionService<TRequest, TResponse>(_unitOfWork);
}