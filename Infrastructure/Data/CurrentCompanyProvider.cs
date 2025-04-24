using Core.Interfaces.Factories;
using Microsoft.AspNetCore.Http;
using Microsoft.Identity.Client;
namespace Infrastructure.Data;

public class CurrentCompanyProvider : ICurrentCompanyProvider
{ 
   // IHttp
   IHttpContextAccessor _httpContextAccessor;

   public CurrentCompanyProvider(IHttpContextAccessor httpContextAccessor)
   => _httpContextAccessor = httpContextAccessor;
   
    public string GetCurrentCompanyId()
    {
        var companyId = _httpContextAccessor.HttpContext?.User?.FindFirst("CompanyId")?.Value;
        /*
        if (string.IsNullOrEmpty(companyId))
        {
            throw new InvalidOperationException("CompanyId not found in user claims.");
        } */
        return companyId;
    }
}