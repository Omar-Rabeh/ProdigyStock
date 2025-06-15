using System.Net;
using Core.Exceptions;
using Core.Interfaces.Factories;
using Microsoft.AspNetCore.Http;
using Microsoft.Identity.Client;
namespace Infrastructure.Data;

public class CurrentCompanyProvider : ICurrentCompanyProvider
{ 
   IHttpContextAccessor _httpContextAccessor;

   public CurrentCompanyProvider(IHttpContextAccessor httpContextAccessor)
   {
    //_httpContextAccessor = httpContextAccessor;
    _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
   }
    public string GetCurrentCompanyId()
    {
        var companyId = _httpContextAccessor.HttpContext?.Request.Headers["X-Company-Id"].FirstOrDefault();
        if (string.IsNullOrEmpty(companyId))
        {
            throw new ResultException("CompanyId not found in request headers.","Please Determined the CompanyId",(int)HttpStatusCode.Unauthorized);
        }
       // var companyId = _httpContextAccessor.HttpContext?.User?.FindFirst("CompanyId")?.Value;
        /*
        if (string.IsNullOrEmpty(companyId))
        {
            throw new InvalidOperationException("CompanyId not found in user claims.");
        } */
        return companyId;
    }
}