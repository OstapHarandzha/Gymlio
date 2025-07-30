using GymlioAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymlioAPI.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.Property(u => u.FirstName).IsRequired().HasMaxLength(DatabaseConstraints.StandardStringLength);
        builder.Property(u => u.LastName).IsRequired().HasMaxLength(DatabaseConstraints.StandardStringLength);
        builder.Property(u => u.DateOfBirth).IsRequired();
        builder.Property(u => u.Gender).HasMaxLength(DatabaseConstraints.StandardStringLength);
    }
}