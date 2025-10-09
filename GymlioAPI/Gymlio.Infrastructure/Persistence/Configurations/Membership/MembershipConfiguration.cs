using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gymlio.Infrastructure.Persistence.Configurations.Membership;

public class MembershipConfiguration : IEntityTypeConfiguration<Domain.Entities.Membership.Membership>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Membership.Membership> builder)
    {
        builder.HasKey(m => m.Id);
        builder.Property(m => m.MembershipName).IsRequired().HasMaxLength(DatabaseConstraints.StandardStringLength);
        builder.Property(m => m.Price).IsRequired().HasColumnType(DatabaseConstraints.DecimalColumnType);
        builder.Property(m => m.AmountOfPersonalTrainingsPerWeek).IsRequired();
        builder.Property(m => m.Description).IsRequired().HasMaxLength(DatabaseConstraints.DescriptiveStringLength);
    }
}