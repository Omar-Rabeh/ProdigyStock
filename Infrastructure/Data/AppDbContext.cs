using System.Reflection;
using Core.Entities.Categories;
using Core.Interfaces.Factories;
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
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        modelBuilder.Entity<Category>().HasQueryFilter(c => c.CompanyId == _companyProvider.GetCurrentCompanyId());
        
        foreach (var relationship in modelBuilder.Model.GetEntityTypes()
                     .SelectMany(e => e.GetForeignKeys()))
        {
            // Set delete behavior to Restrict
            relationship.DeleteBehavior = DeleteBehavior.Restrict;
        }
        
    }
    
    
    public override int SaveChanges()
    {
        var currentCompanyId = _companyProvider.GetCurrentCompanyId();

        foreach (var entry in ChangeTracker.Entries<ITenantEntity>().Where(e => e.State == EntityState.Added))
        {
            entry.Entity.CompanyId = currentCompanyId;
        }

        return base.SaveChanges();
    }
}