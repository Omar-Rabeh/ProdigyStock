using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Company;

namespace APIs.Endpoints.Companies.Update;

public class Companies(ServiceFactory<CompanyOperationsContract, CompanyContract> serviceFactory) : SharedApisController
{
    private readonly ServiceFactory<CompanyOperationsContract, CompanyContract> _serviceFactory = serviceFactory;

    [HttpPut(Routes.CompaniesRoutes.Update)]
    //[HttpPost]
    public async Task<ActionResult> UpdateCompany([FromRoute] string companyId,[FromBody] CompanyOperationsContract parms)
    {
        var services = _serviceFactory.BuildCompanyServices();
        await services.Update(companyId , parms);
        
        return  Ok("Object is Updated");
    }
}