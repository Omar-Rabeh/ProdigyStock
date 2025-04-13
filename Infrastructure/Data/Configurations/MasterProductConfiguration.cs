using Core.Entities.MasterProducts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class MasterProductConfiguration : IEntityTypeConfiguration<MasterProduct>   
{
    public void Configure(EntityTypeBuilder<MasterProduct> builder)
    {
        builder.ToTable("MasterProducts");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        
        builder.HasIndex(p => p.MasterProductId).IsUnique();

        
        builder.Property(p => p.Name).HasMaxLength(30);

        // Company
        /*
        builder.HasOne(x => x.Company).WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.l);
        */
    }
}