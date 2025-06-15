using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Configurations.IdentityApp;

public static class ConfigurationHelper
{
    public static void ApplyConfigurationsForIdentity(ModelBuilder modelBuilder )
    {
        modelBuilder.ApplyConfiguration(new AddressConfiguration());
        modelBuilder.ApplyConfiguration(new AppUserConfiguration());
        
    }
    
    public static void ApplyConfigurations(ModelBuilder modelBuilder )
    {
        modelBuilder.ApplyConfiguration(new CategoryConfiguration());
        modelBuilder.ApplyConfiguration(new CompanyConfiguration());
        modelBuilder.ApplyConfiguration(new InventoryConfiguration());
        modelBuilder.ApplyConfiguration(new MasterProductConfiguration());
        modelBuilder.ApplyConfiguration(new OrderConfiguration());
        modelBuilder.ApplyConfiguration(new OrderDetailConfiguration());
        modelBuilder.ApplyConfiguration(new ProductConfiguration());
        modelBuilder.ApplyConfiguration(new TransactionConfiguration());
        modelBuilder.ApplyConfiguration(new VariantDimensionConfiguration());
        modelBuilder.ApplyConfiguration(new VariantTypeConfiguration());
        modelBuilder.ApplyConfiguration(new WarehouseConfiguration());
    }
    
    public static void SetDeleteBehavior(ModelBuilder modelBuilder, DeleteBehavior deleteBehavior)
    {
        
        // Apply global settings like DeleteBehavior.Restrict
        foreach (var relationship in modelBuilder.Model.GetEntityTypes()
                     .Where(e => !e.IsOwned())
                     .SelectMany(e => e.GetForeignKeys()))
        {
            relationship.DeleteBehavior = deleteBehavior;
        }
    }
    
    
}