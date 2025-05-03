using Core.Entities.VariantDimensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class VariantDimensionConfiguration : IEntityTypeConfiguration<VariantDimension>
{
    public void Configure(EntityTypeBuilder<VariantDimension> builder)
    {
        builder.ToTable("VariantDimensions");
        builder.HasKey(x => new { x.ProductId, x.VariantTypeId});

        builder.HasAlternateKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        
        builder.Property(x => x.Value).HasMaxLength(40);
        
        builder.HasOne(x => x.Company).WithMany() 
            .HasForeignKey(x => x.CompanyId);
        //  .OnDelete(DeleteBehavior.Restrict);
        // */
    }
}