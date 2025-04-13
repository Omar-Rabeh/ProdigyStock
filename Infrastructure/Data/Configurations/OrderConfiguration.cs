using Core.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        
        builder.HasIndex(p => p.OrderId).IsUnique();

        builder.Property(o => o.TotalAmount).HasPrecision(10, 3);
        
        builder.Property(o => o.OrderStatus)
            .HasConversion( os => os.ToString() , s => (OrderStatus) Enum.Parse(typeof(OrderStatus), s) );
       /* 
        builder.HasOne(x => x.Company).WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
            */
    }
}