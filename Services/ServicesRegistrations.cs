using Core.Interfaces.Factories;
using Core.Interfaces.IdentityServices;
using Core.Interfaces.Services;
using Core.Interfaces.Tokens;
using Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;
using Services.Factories;
using Services.ServiceImplementations.IdentityServices.TokenSevices;
using Services.ServiceImplementations.IdentityServices.UserServices;

namespace Services;

public static class ServicesRegistrations
{
    public static IServiceCollection AddServicesRegistrations( this IServiceCollection services)
    { 
       services.AddScoped(typeof(ServiceFactory<,>));
       services.AddScoped<IdentityServiceFactory>();
       services.AddScoped<AppServiceFactory>();
       services.AddScoped<ITokenService, TokenService>();
       services.AddScoped<IUserService, UserService>();
      // services.AddScoped<, UserService>();
       

        return services;
    }
}