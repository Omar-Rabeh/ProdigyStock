using Core.Interfaces.Factories;
using Core.Interfaces.Services;
using Services.ServiceImplementations.CategoryServices;
using Services.ServiceImplementations.CompanyServices;

namespace Services.Factories;

public class ServiceFactory <TRequest, TResponse>(IUnitOfWork unitOfWork)
{
    private IUnitOfWork _unitOfWork = unitOfWork;
    
    public  IGenericServices<TRequest, TResponse,string> BuildCompanyServices()
        => new CompanyService<TRequest, TResponse>(_unitOfWork);
    
    public  IGenericServices<TRequest, TResponse,Guid> BuildCategoryServices()
        => new CategoryService<TRequest, TResponse>(_unitOfWork);
    
}