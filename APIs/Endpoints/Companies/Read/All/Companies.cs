using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Company;

namespace APIs.Endpoints.Companies.Read.All;

public class Companies(ServiceFactory<CompanyOperationsContract,CompanyContract> serviceFactory) : SharedApisController
{
    private readonly ServiceFactory<CompanyOperationsContract, CompanyContract> _serviceFactory = serviceFactory;
    
    [HttpGet(Routes.CompaniesRoutes.BaseUrl)]
    public async Task<IReadOnlyList<CompanyContract>> GetCompanies()
    {
        var companyServices = _serviceFactory.BuildCompanyServices();
        
        var  result = await companyServices.Read();
        
        return result;
        

    }

}