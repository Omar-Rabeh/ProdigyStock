using Core.Entities.Companies;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.ToTable("Companies");
        builder.HasKey(x => x.CompanyId);
        
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        
        builder.HasIndex(p => p.Id).IsUnique();
        
        builder.Property(x => x.Name).HasMaxLength(30);
        
    }
}