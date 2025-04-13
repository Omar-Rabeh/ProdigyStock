using Core.Entities.Warehouses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
{
    public void Configure(EntityTypeBuilder<Warehouse> builder)
    {
        builder.ToTable("Warehouses");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        
        builder.HasIndex(p => p.WarehouseId).IsUnique();

        builder.Property(x => x.Name).HasMaxLength(300);
        builder.Property(w => w.Capacity).HasPrecision(10, 3);


        builder.OwnsOne(w => w.Location , l => l.WithOwner());
        // builder.Property(x => x.Location).HasMaxLength(300);
        /*
        builder.HasOne(x => x.Company).WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
        */
        
    }
}