using Core.Entities.MasterProducts;
using Core.Entities.VariantTypes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class VariantTypeConfiguration : IEntityTypeConfiguration<VariantType> 
{
    public void Configure(EntityTypeBuilder<VariantType> builder)
    {
        builder.ToTable("VariantTypes");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        
        builder.HasIndex(p => p.VariantTypeId).IsUnique();

        builder.Property(x => x.Name).HasMaxLength(30);

        /*
        builder.HasOne(vt => vt.Company).WithMany()
            .HasForeignKey(vt => vt.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
            */
        
    }
}