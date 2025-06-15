using Core.Interfaces;
using Core.Interfaces.Factories;
using Core.Interfaces.Repositories;
using Infrastructure.Data;
using Infrastructure.Data.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class InfrastructureRegistrations
{
    public static IServiceCollection AddStockContext(this IServiceCollection services, string connectionString)
        => services.AddDbContext<AppDbContext>(o => o.UseSqlServer(connectionString));

    
    public static IServiceCollection AddAppIdentityContext(this IServiceCollection services, string connectionString)
        => services.AddDbContext<AppIdentityDbContext>(o => o.UseSqlServer(connectionString));
    
    //public static IServiceCollection AddUnitOfWork( this IServiceCollection services)
    //=>  services.AddScoped<IUnitOfWork,UnitOfWork>();
    
    public static IServiceCollection AddUnitOfWork( this IServiceCollection services)
        =>  services.AddScoped(typeof(IUnitOfWork<>),typeof(UnitOfWork<>));
    
    public static IServiceCollection AddCurrentCompanyService( this IServiceCollection services)
        =>  services.AddScoped<ICurrentCompanyProvider, CurrentCompanyProvider>();

    
    
}