using Core.Entities.Transactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("Transactions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        
        builder.HasIndex(p => p.TransactionId).IsUnique();
        
        builder.Property(x => x.Notes).HasMaxLength(300);
        
        builder.Property(t => t.Quantity).HasPrecision(10, 3);

        
        builder.Property(x => x.TransactionType)
            .HasConversion(t => t.ToString(), t => (TransactionType) Enum.Parse(typeof(TransactionType), t));
        
        
       /*
        builder.Property(O => O.Subtotal)
            .HasColumnType("decimal(18,2)");
            */
    }
}