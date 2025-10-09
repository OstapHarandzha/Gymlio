using Gymlio.Domain.Entities;
using Gymlio.Domain.Entities.Membership;
using Gymlio.Domain.Entities.Trainings;
using Gymlio.Infrastructure.Persistence.Configurations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Gymlio.Infrastructure.Persistence;

public class ApplicationDbContext : IdentityDbContext<User, IdentityRole, string>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //This is required for IdentityDbContext
        base.OnModelCreating(modelBuilder);
        
        //To apply all configurations
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(UserConfiguration).Assembly);
    }

    public DbSet<Payment> Payments { get; set; }
    public DbSet<Membership> Memberships { get; set; }
    public DbSet<Amenity> Amenities { get; set; }
    public DbSet<Trainer> Trainers { get; set; }
    public DbSet<PersonalTraining> PersonalTrainings { get; set; }
    public DbSet<GroupTraining> GroupTrainings { get; set; }
    public DbSet<Equipment> Equipment { get; set; }
}