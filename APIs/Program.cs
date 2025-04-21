using Infrastructure;
using Services;

namespace APIs;

public class Program
{
    public static void Main(string[] args)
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
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();
        
        app.Run();
    }
}