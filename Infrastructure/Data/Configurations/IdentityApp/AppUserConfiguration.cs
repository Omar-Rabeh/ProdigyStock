using Core.Entities.IdentityCycle;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations.IdentityApp;

public class AppUserConfiguration: IEntityTypeConfiguration<AppUser>
{
    public void Configure(EntityTypeBuilder<AppUser> builder)
    {
        builder.ToTable("AppUsers");
        builder.HasKey(e => e.Id);
        builder.Property(p => p.FName).HasMaxLength(50);
        builder.Property(p => p.LName).HasMaxLength(50);
        builder.Property(p => p.Name).HasMaxLength(100);

        builder.Property(x => x.UserType)
            .HasConversion(t => t.ToString(), t => (UserType) Enum.Parse(typeof(UserType), t));

    }
}