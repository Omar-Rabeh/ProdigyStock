using Core.Entities.IdentityCycle;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations.IdentityApp;

public class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        builder.ToTable ("Addresses");
        builder.HasKey  (x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(p => p.Name).HasMaxLength(50);
        builder.Property(p => p.Street).HasMaxLength(50);
        builder.Property(p => p.City).HasMaxLength(50);
        builder.Property(p => p.Country).HasMaxLength(50);
        
        builder.HasOne(x => x.AppUser).WithMany(m => m.Addresses)
            .HasForeignKey(a => a.UserId );
          //  .OnDelete(DeleteBehavior.Cascade);
    }
}