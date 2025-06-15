using System.Reflection;
using Core.Entities;
using Core.Entities.Categories;
using Core.Interfaces.Factories;
using Infrastructure.Data.Configurations.IdentityApp;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class AppDbContext : DbContext
{
    private readonly ICurrentCompanyProvider _companyProvider;

    public AppDbContext(DbContextOptions<AppDbContext> options,ICurrentCompanyProvider currentCompanyProvider) : base(options)
    {
        _companyProvider = currentCompanyProvider;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        ConfigurationHelper.ApplyConfigurations(modelBuilder);    
        ConfigurationHelper.SetDeleteBehavior(modelBuilder, DeleteBehavior.Restrict);

       /*
        foreach (var relationship in modelBuilder.Model.GetEntityTypes()
                     .Where(e => !e.IsOwned()) // ✅ Skip owned types like Location
                     .SelectMany(e => e.GetForeignKeys()))
        {
            relationship.DeleteBehavior = DeleteBehavior.Restrict;
        }
        */
    }
    
    
    public override int SaveChanges()
    {
        var currentCompanyId = _companyProvider.GetCurrentCompanyId();

        foreach (var entry in ChangeTracker.Entries<ITenantEntity>().Where(e => e.State == EntityState.Added))
        {
            entry.Entity.CompanyId = "BRA"; //currentCompanyId;
        }

        return base.SaveChanges();
    }
    
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
       // Console.WriteLine("SaveChangesAsync $$$$$$$$$$$$$$");
        var currentCompanyId = _companyProvider.GetCurrentCompanyId();
        if (string.IsNullOrEmpty(currentCompanyId))
        {
         //   throw new InvalidOperationException("No CompanyId provided for tenant-specific operation.");
        }

        foreach (var entry in ChangeTracker.Entries<ITenantEntity>().Where(e => e.State == EntityState.Added))
        {
            entry.Entity.CompanyId = "BRA"; //currentCompanyId;
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}