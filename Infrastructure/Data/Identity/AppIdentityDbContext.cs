using System.Reflection;
using Core.Entities.IdentityCycle;
using Core.Interfaces.Factories;
using Infrastructure.Data.Configurations.IdentityApp;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Identity;

public class AppIdentityDbContext : IdentityDbContext<AppUser>
{
    private readonly ICurrentCompanyProvider _companyProvider;

    public AppIdentityDbContext(DbContextOptions<AppIdentityDbContext> options,ICurrentCompanyProvider currentCompanyProvider) : base(options)
    {
        _companyProvider = currentCompanyProvider;
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
       // modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
       
       ConfigurationHelper.ApplyConfigurationsForIdentity(modelBuilder); 
       ConfigurationHelper.SetDeleteBehavior(modelBuilder, DeleteBehavior.Restrict);
       
       
       
     //  modelBuilder.Entity<ITenantEntity>().HasQueryFilter(e => e.CompanyId == _companyProvider.GetCurrentCompanyId());
       
      // modelBuilder.Entity<AppUser>().HasQueryFilter(e => e.CompanyId == _companyProvider.GetCurrentCompanyId());
      // modelBuilder.Entity<Address>().HasQueryFilter(e => e.CompanyId == _companyProvider.GetCurrentCompanyId());
    }

    /*
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        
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
    */
   // public DbSet<Address> Addresses { get; set; }

   
   public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
   {
       var currentCompanyId = _companyProvider.GetCurrentCompanyId();
       if (string.IsNullOrEmpty(currentCompanyId))
       {
           //   throw new InvalidOperationException("No CompanyId provided for tenant-specific operation.");
       }

       foreach (var entry in ChangeTracker.Entries<ITenantEntity>().Where(e => e.State == EntityState.Added))
       {
           entry.Entity.CompanyId =  currentCompanyId;
       }

       return await base.SaveChangesAsync(cancellationToken);
   }
   
}