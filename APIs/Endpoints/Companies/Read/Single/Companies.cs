using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Company;

namespace APIs.Endpoints.Companies.Read.Single;

public class Companies(ServiceFactory<CompanyOperationsContract,CompanyContract> serviceFactory) : SharedApisController
{
    private readonly ServiceFactory<CompanyOperationsContract, CompanyContract> _serviceFactory = serviceFactory;
    
    [HttpGet(Routes.CompaniesRoutes.ReadById)]
   
    public async Task<CompanyContract> GetCompany( string companyId)
    {
        var companyServices = _serviceFactory.BuildCompanyServices();
        var  result = await companyServices.ReadById(companyId);
        return result;
        
    }

}