using APIs.Middlewares;
using Infrastructure;
using Infrastructure.Data;
using Services;

namespace APIs;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var connectionString = builder.Configuration.GetSection("ConnectionStrings:StockDB")
                                        ?? throw new Exception("No connection string");
        
        // Add services to the container.
        builder.Services.AddAuthorization();
        builder.Services.AddControllers();
        
        builder.Services.AddOpenApi();

        builder.Services.AddHttpContextAccessor()
            .AddCurrentCompanyService();
        
        builder.Services.AddStockContext(connectionString.Value!)
                        .AddUnitOfWork()
                        .AddServicesRegistrations();
        
        var app = builder.Build();

        // Configure the HTTP request pipeline.
       
        
        if (app.Environment.IsDevelopment())
        {
            await app.UseAutoApplyMigrations<AppDbContext>();
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();
        
        app.Run();
    }
}