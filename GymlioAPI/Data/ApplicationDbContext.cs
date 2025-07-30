using GymlioAPI.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GymlioAPI.Data;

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
        
        //User
        modelBuilder.Entity<User>(user =>
        {
            user.Property(u => u.FirstName).IsRequired().HasMaxLength(255);
            user.Property(u => u.LastName).IsRequired().HasMaxLength(255);
            user.Property(u => u.DateOfBirth).IsRequired();
            user.Property(u => u.Gender).HasMaxLength(255);
        });
        
        //Payment
        modelBuilder.Entity<Payment>(payment =>
        {
            payment.HasKey(p => p.PaymentId);
            payment.Property(p => p.PaymentDate).IsRequired();
            payment.Property(p => p.Amount).IsRequired().HasColumnType("decimal(10,2)");
            payment.Property(p => p.PaymentMethod).IsRequired().HasMaxLength(255);
        });
        
        //Membership
        modelBuilder.Entity<Membership>(membership =>
        {
            membership.HasKey(m => m.MembershipId);
            membership.Property(m => m.MembershipName).HasMaxLength(255);
            membership.Property(m => m.Price).HasColumnType("decimal(10,2)");
            membership.Property(m => m.AmountOfPersonalTrainingsPerWeek).IsRequired();
            membership.Property(m => m.Description).IsRequired().HasMaxLength(2000);
        });
        
        //Amenity
        modelBuilder.Entity<Amenity>(amenity =>
        {
            amenity.HasKey(a => a.AmenityId);
            amenity.Property(a => a.Name).IsRequired().HasMaxLength(255);
            amenity.Property(a => a.Description).IsRequired().HasMaxLength(2000);
        });
        
        //Trainer
        modelBuilder.Entity<Trainer>(trainer =>
        {
            trainer.HasKey(t => t.TrainerId);
            trainer.Property(t => t.FirstName).IsRequired().HasMaxLength(255);
            trainer.Property(t => t.LastName).IsRequired().HasMaxLength(255);
            trainer.Property(t => t.YearsofExperience).IsRequired();
            trainer.Property(t => t.Email).IsRequired().HasMaxLength(255);
        });
        
        //PersonalTraining
        modelBuilder.Entity<PersonalTraining>(personalTraining =>
        {
            personalTraining.HasKey(p => p.PersonalTrainingId);
            personalTraining.Property(p => p.DurationInMinutes).IsRequired();
            personalTraining.Property(p => p.TotalPrice).IsRequired().HasColumnType("decimal(10,2)");
        });

        //GroupTraining
        modelBuilder.Entity<GroupTraining>(groupTraining =>
        {
            groupTraining.HasKey(g => g.GroupTrainingId);
            groupTraining.Property(gt => gt.GroupTrainingName).IsRequired().HasMaxLength(255);
            groupTraining.Property(gt => gt.LimitOfPeople).IsRequired();
            groupTraining.Property(gt => gt.Price).IsRequired().HasColumnType("decimal(10,2)");
        });
        
        //Equipment
        modelBuilder.Entity<Equipment>(equipment =>
        {
            equipment.HasKey(e => e.EquipmentId);
            equipment.Property(e => e.Name).IsRequired().HasMaxLength(255);
            equipment.Property(e => e.MaxWeight).HasColumnType("decimal(10,2)");
            equipment.Property(e => e.BuyDate).IsRequired();
        });
    }

    public DbSet<Payment> Payments { get; set; }
    public DbSet<Membership> Memberships { get; set; }
    public DbSet<Amenity> Amenities { get; set; }
    public DbSet<Trainer> Trainers { get; set; }
    public DbSet<PersonalTraining> PersonalTrainings { get; set; }
    public DbSet<GroupTraining> GroupTrainings { get; set; }
    public DbSet<Equipment> Equipment { get; set; }
}