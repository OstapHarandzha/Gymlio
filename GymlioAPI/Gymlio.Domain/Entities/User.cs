using System.Collections.ObjectModel;
using Gymlio.Domain.Entities.Trainings;
using Microsoft.AspNetCore.Identity;

namespace Gymlio.Domain.Entities;

public class User : IdentityUser
{
    public string FirstName { get; set; }
    
    public string LastName { get; set; }
    
    public DateTime DateOfBirth { get; set; }
    
    public string? Gender { get; set; }
    
    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
    
    public ICollection<Payment> Payments { get; set; } = new Collection<Payment>();
    public ICollection<Membership.Membership> Memberships { get; set; } = new Collection<Membership.Membership>();
    public ICollection<GroupTraining> GroupTrainings { get; set; } = new Collection<GroupTraining>();
}