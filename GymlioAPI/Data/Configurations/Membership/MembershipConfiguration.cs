using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymlioAPI.Data.Configurations.Membership;

public class MembershipConfiguration : IEntityTypeConfiguration<Models.Membership.Membership>
{
    public void Configure(EntityTypeBuilder<Models.Membership.Membership> builder)
    {
        builder.HasKey(m => m.MembershipId);
        builder.Property(m => m.MembershipName).HasMaxLength(DatabaseConstraints.StandardStringLength);
        builder.Property(m => m.Price).HasColumnType(DatabaseConstraints.DecimalColumnType);
        builder.Property(m => m.AmountOfPersonalTrainingsPerWeek).IsRequired();
        builder.Property(m => m.Description).IsRequired().HasMaxLength(DatabaseConstraints.DescriptiveStringLength);
    }
}