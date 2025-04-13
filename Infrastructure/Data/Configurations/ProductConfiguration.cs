using Core.Entities.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        
        builder.HasIndex(p => p.ProductId).IsUnique();
        
        builder.Property(x => x.Name).HasMaxLength(30);
        builder.Property(x => x.Description).HasMaxLength(300);
        builder.Property(x => x.PictureUrl).HasMaxLength(500);
        
        
        builder.Property(p => p.UnitPrice).HasPrecision(10, 3);
        builder.Property(p => p.ProfitPerUnit).HasPrecision(10, 3);
        builder.Property(p => p.ProductionCost).HasPrecision(10, 3);
        builder.Property(p => p.TaxCost).HasPrecision(10, 3);

        /*
        builder.HasOne(x => x.Company).WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
            */
        
        
    }
}