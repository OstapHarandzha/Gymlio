using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace GymlioAPI.Models;

public class User : IdentityUser
{
    [Required]
    [StringLength(255, MinimumLength = 2)]
    public string FirstName { get; set; }
    
    [Required]
    [StringLength(255, MinimumLength = 2)]
    public string LastName { get; set; }
    
    [Required]
    public DateTime DateOfBirth { get; set; }
    
    [StringLength(255)]
    public string? Gender { get; set; }
    
    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
    
    //Navigation property
    public List<Payment> Payments { get; set; } = new();
    public List<Membership> Memberships { get; set; } = new();
    public List<GroupTraining> GroupTrainings { get; set; } = new();
}