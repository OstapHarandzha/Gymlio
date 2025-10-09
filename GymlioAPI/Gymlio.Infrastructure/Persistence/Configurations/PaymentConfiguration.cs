using Gymlio.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gymlio.Infrastructure.Persistence.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.PaymentDate).IsRequired();
        builder.Property(p => p.Amount).IsRequired().HasColumnType(DatabaseConstraints.DecimalColumnType);
        builder.Property(p => p.PaymentMethod).IsRequired().HasMaxLength(DatabaseConstraints.StandardStringLength);
    }
}