using Core.Interfaces.Factories;
using Core.Interfaces.Services;
using Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;
using Services.Factories;

namespace Services;

public static class ServicesRegistrations
{
    public static IServiceCollection AddServicesRegistrations( this IServiceCollection services)
    {
       services.AddScoped(typeof(ServiceFactory<,>));
        return services;
    }
}