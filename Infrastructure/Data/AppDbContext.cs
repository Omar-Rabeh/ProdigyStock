using System.Reflection;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

       /* modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys())
            .Select(e => e.DeleteBehavior == DeleteBehavior.Restrict);*/
        
        foreach (var relationship in modelBuilder.Model.GetEntityTypes()
                     .SelectMany(e => e.GetForeignKeys()))
        {
            // Set delete behavior to Restrict
            relationship.DeleteBehavior = DeleteBehavior.Restrict;
        }
        
    }
}