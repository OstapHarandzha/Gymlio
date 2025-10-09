using Gymlio.Domain.Entities.Trainings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gymlio.Infrastructure.Persistence.Configurations.Trainings;

public class PersonalTrainingConfiguration : IEntityTypeConfiguration<PersonalTraining>
{
    public void Configure(EntityTypeBuilder<PersonalTraining> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.DurationInMinutes).IsRequired();
        builder.Property(p => p.TotalPrice).IsRequired().HasColumnType(DatabaseConstraints.DecimalColumnType);
    }
}