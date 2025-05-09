using Microsoft.EntityFrameworkCore;

namespace APIs.Middlewares;

public static class AutoApplyMigrations
{
    public  static async Task<IApplicationBuilder> UseAutoApplyMigrations<T>(this WebApplication app) where T : DbContext
    {
        using var scope = app.Services.CreateScope(); 
        var services = scope.ServiceProvider; 
        
        var loggerFactory = services.GetRequiredService<ILoggerFactory>();
        try
        {
            var dbContext = services.GetRequiredService<T>(); 

            await dbContext.Database.MigrateAsync();

        }
        catch (Exception e)
        {
            var logger = loggerFactory.CreateLogger<Program>();
            logger.LogError(e, "An Error Occurred  During Apply Database");
        }
        
        return app;
    } 
}