using Core.Entities.VariantDimensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class VariantDimensionConfiguration : IEntityTypeConfiguration<VariantDimension>
{
    public void Configure(EntityTypeBuilder<VariantDimension> builder)
    {
        builder.ToTable("VariantDimensions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        
        builder.HasIndex(p => p.VariantDimensionId).IsUnique();
        
        builder.Property(x => x.Value).HasMaxLength(30);
        
        builder.HasOne(x => x.Company).WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}