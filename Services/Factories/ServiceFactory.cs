using Core.Interfaces.Factories;
using Core.Interfaces.Services;
using Services.ServicesImplementations.CompaniesImplementations;

namespace Services.Factories;

public class ServiceFactory <TRequest, TResponse>(IUnitOfWork unitOfWork)
{
    private IUnitOfWork _unitOfWork = unitOfWork;
    
    public  IGenericServices<TRequest, TResponse> BuildCompanyServices()
        => new CompaniesServices<TRequest, TResponse>(_unitOfWork);
    
   
    
}