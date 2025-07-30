using GymlioAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymlioAPI.Data.Configurations;

public class TrainerConfiguration : IEntityTypeConfiguration<Trainer>
{
    public void Configure(EntityTypeBuilder<Trainer> builder)
    {
        builder.HasKey(t => t.TrainerId);
        builder.Property(t => t.FirstName).IsRequired().HasMaxLength(DatabaseConstraints.StandardStringLength);
        builder.Property(t => t.LastName).IsRequired().HasMaxLength(DatabaseConstraints.StandardStringLength);
        builder.Property(t => t.YearsofExperience).IsRequired();
        builder.Property(t => t.Email).IsRequired().HasMaxLength(DatabaseConstraints.StandardStringLength);
    }
}