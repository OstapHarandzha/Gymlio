using Gymlio.Domain.Entities.Membership;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gymlio.Infrastructure.Persistence.Configurations.Membership;

public class AmenityConfiguration : IEntityTypeConfiguration<Amenity>
{
    public void Configure(EntityTypeBuilder<Amenity> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Name).IsRequired().HasMaxLength(DatabaseConstraints.StandardStringLength);
        builder.Property(a => a.Description).IsRequired().HasMaxLength(DatabaseConstraints.DescriptiveStringLength);
    }
}