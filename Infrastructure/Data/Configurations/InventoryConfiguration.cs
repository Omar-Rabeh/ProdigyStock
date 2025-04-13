using Core.Entities.Inventories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class InventoryConfiguration : IEntityTypeConfiguration<Inventory>
{
    public void Configure(EntityTypeBuilder<Inventory> builder)
    {
        builder.ToTable("Inventories");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        
        builder.HasIndex(p => p.InventoryId).IsUnique();

        builder.Property(i => i.Quantity).HasPrecision(10, 3);
        builder.Property(i => i.ReorderLevel).HasPrecision(10, 3);
        builder.Property(i => i.SafetyStock).HasPrecision(10, 3);


        // builder.Property(x => x.Notes).HasMaxLength(300);
        /*
        builder.HasOne(x => x.Company).WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
            */
    }
}