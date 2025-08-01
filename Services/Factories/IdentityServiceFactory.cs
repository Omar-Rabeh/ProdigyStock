using Core.Entities.IdentityCycle;
using Core.Interfaces.Factories;
using Core.Interfaces.IdentityServices;
using Core.Interfaces.Tokens;
using Infrastructure.Data.Identity;
using Microsoft.AspNetCore.Identity;
using Services.ServiceImplementations.IdentityServices.UserServices;
using Shared.Contracts.Company;

namespace Services.Factories;

public class IdentityServiceFactory(IUnitOfWork<AppIdentityDbContext> identityContext ,
                                    UserManager<AppUser> userManager, 
                                    SignInManager<AppUser> signInManager, 
                                    ITokenService tokenService
                                 ,AppServiceFactory  serviceFactory)
{

    public IUserService BuildUserServices()
        => new UserService(userManager , signInManager , tokenService,serviceFactory);


}