using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Company;

namespace APIs.Endpoints.Companies.Create;


public class Companies(ServiceFactory<CompanyOperationsContract, CompanyContract> serviceFactory) : SharedApisController
{
    private readonly ServiceFactory<CompanyOperationsContract, CompanyContract> _serviceFactory = serviceFactory;
    
   [HttpPost(Routes.CompaniesRoutes.BaseUrl)]
   //[HttpPost]
    public async Task<string> CreateProduct([FromBody] CompanyOperationsContract parms)
    {
        var companyServices = _serviceFactory.BuildCompanyServices();
       // var x = new CompanyOperationsContract();
      //  x.Name = parms;
        
        
        var  result = await companyServices.Create(parms);
        
        return result.Name;
        

    }
}