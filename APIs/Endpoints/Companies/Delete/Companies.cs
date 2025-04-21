using Microsoft.AspNetCore.Mvc;
using Services.Factories;
using Shared.Contracts.Company;

namespace APIs.Endpoints.Companies.Delete;

public class Companies(ServiceFactory<CompanyOperationsContract, CompanyContract> serviceFactory) : SharedApisController
{
    
    private readonly ServiceFactory<CompanyOperationsContract, CompanyContract> _serviceFactory = serviceFactory;

    [HttpDelete(Routes.CompaniesRoutes.Delete)]
    public async Task<ActionResult> DeleteCompany([FromRoute] string companyId)
    {
        var services = _serviceFactory.BuildCompanyServices();
        await services.Delete(companyId );
        
        return  Ok("Company is Deleted");
    }
}