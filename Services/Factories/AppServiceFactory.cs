using Core.Interfaces.Factories;
using Core.Interfaces.Services;
using Infrastructure.Data;
using Services.ServiceImplementations.CompanyServices;
using Shared.Contracts.Company;

namespace Services.Factories;

public class AppServiceFactory(IUnitOfWork<AppDbContext> unitOfWork )
{
    public  IGenericServices<CompanyOperationsContract, CompanyContract,string>  BuildCompanyServices()
        => new CompanyService<CompanyOperationsContract, CompanyContract>(unitOfWork);
    
    
}