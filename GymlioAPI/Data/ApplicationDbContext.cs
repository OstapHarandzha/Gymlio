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
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Membership> Memberships { get; set; }
    public DbSet<Amenty> Amenties { get; set; }
    public DbSet<Trainer> Trainers { get; set; }
    public DbSet<PersonalTraining> PersonalTrainings { get; set; }
    public DbSet<GroupTraining> GroupTrainings { get; set; }
    public DbSet<Equipment> Equipment { get; set; }
}