using Gymlio.Domain.Entities.Trainings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gymlio.Infrastructure.Persistence.Configurations.Trainings;

public class GroupTrainingConfiguration : IEntityTypeConfiguration<GroupTraining>
{
    public void Configure(EntityTypeBuilder<GroupTraining> builder)
    {
        builder.HasKey(g => g.Id);
        builder.Property(gt => gt.GroupTrainingName).IsRequired().HasMaxLength(DatabaseConstraints.StandardStringLength);
        builder.Property(gt => gt.LimitOfPeople).IsRequired();
        builder.Property(gt => gt.Price).IsRequired().HasColumnType(DatabaseConstraints.DecimalColumnType);
    }
}