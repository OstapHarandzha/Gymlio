using GymlioAPI.Models.Membership;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymlioAPI.Data.Configurations.Membership;

public class AmenityConfiguration : IEntityTypeConfiguration<Amenity>
{
    public void Configure(EntityTypeBuilder<Amenity> builder)
    {
        builder.HasKey(a => a.AmenityId);
        builder.Property(a => a.Name).IsRequired().HasMaxLength(DatabaseConstraints.StandardStringLength);
        builder.Property(a => a.Description).IsRequired().HasMaxLength(DatabaseConstraints.DescriptiveStringLength);
    }
}