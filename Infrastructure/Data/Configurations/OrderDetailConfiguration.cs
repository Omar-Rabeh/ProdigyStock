using Core.Entities.OrderDetails;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class OrderDetailConfiguration : IEntityTypeConfiguration<OrderDetail>
{
    public void Configure(EntityTypeBuilder<OrderDetail> builder)
    {
        builder.ToTable("OrderDetails");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        
        builder.HasIndex(p => p.OrderDetailId).IsUnique();
        
        builder.Property(d => d.Quantity).HasPrecision(10, 3);
        builder.Property(d => d.UnitPrice).HasPrecision(10, 3);
        builder.Property(d => d.TotalPrice).HasPrecision(10, 3);

      /*  builder.HasOne(x => x.Company).WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);*/
    }
}