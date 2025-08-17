using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymlioAPI.Data.Configurations.Membership;

public class MembershipConfiguration : IEntityTypeConfiguration<Models.Membership.Membership>
{
    public void Configure(EntityTypeBuilder<Models.Membership.Membership> builder)
    {
        builder.HasKey(m => m.Id);
        builder.Property(m => m.MembershipName).IsRequired().HasMaxLength(DatabaseConstraints.StandardStringLength);
        builder.Property(m => m.Price).IsRequired().HasColumnType(DatabaseConstraints.DecimalColumnType);
        builder.Property(m => m.AmountOfPersonalTrainingsPerWeek).IsRequired();
        builder.Property(m => m.Description).IsRequired().HasMaxLength(DatabaseConstraints.DescriptiveStringLength);
    }
}