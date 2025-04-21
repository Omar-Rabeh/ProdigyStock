using Core.Interfaces;
using Core.Interfaces.Factories;
using Core.Interfaces.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class InfrastructureRegistrations
{
    public static IServiceCollection AddStockContext(this IServiceCollection services, string connectionString)
        => services.AddDbContext<AppDbContext>(o => o.UseSqlServer(connectionString));

    public static IServiceCollection AddUnitOfWork( this IServiceCollection services)
    =>  services.AddScoped<IUnitOfWork,UnitOfWork>();
    
    public static IServiceCollection AddCurrentCompanyService( this IServiceCollection services)
        =>  services.AddScoped<ICurrentCompanyProvider, CurrentCompanyProvider>();

    
    
}