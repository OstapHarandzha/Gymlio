using GymlioAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymlioAPI.Data.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.HasKey(p => p.PaymentId);
        builder.Property(p => p.PaymentDate).IsRequired();
        builder.Property(p => p.Amount).IsRequired().HasColumnType(DatabaseConstraints.DecimalColumnType);
        builder.Property(p => p.PaymentMethod).IsRequired().HasMaxLength(DatabaseConstraints.StandardStringLength);
    }
}