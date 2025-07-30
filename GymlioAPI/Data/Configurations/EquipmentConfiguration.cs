using GymlioAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymlioAPI.Data.Configurations;

public class EquipmentConfiguration : IEntityTypeConfiguration<Equipment>
{
    public void Configure(EntityTypeBuilder<Equipment> builder)
    {
        builder.HasKey(e => e.EquipmentId);
        builder.Property(e => e.Name).IsRequired().HasMaxLength(DatabaseConstraints.StandardStringLength);
        builder.Property(e => e.MaxWeight).HasColumnType(DatabaseConstraints.DecimalColumnType);
        builder.Property(e => e.BuyDate).IsRequired();
    }
}