using GymlioAPI.Models.Trainings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymlioAPI.Data.Configurations.Trainings;

public class PersonalTrainingConfiguration : IEntityTypeConfiguration<PersonalTraining>
{
    public void Configure(EntityTypeBuilder<PersonalTraining> builder)
    {
        builder.HasKey(p => p.PersonalTrainingId);
        builder.Property(p => p.DurationInMinutes).IsRequired();
        builder.Property(p => p.TotalPrice).IsRequired().HasColumnType(DatabaseConstraints.DecimalColumnType);
    }
}