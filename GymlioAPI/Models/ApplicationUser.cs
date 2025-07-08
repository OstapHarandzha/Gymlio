using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace GymlioAPI.Models;

[Table(nameof(ApplicationUser))]
public class ApplicationUser : IdentityUser<int>
{
    public string? FirstName { get; set; }
    
    public string? LastName { get; set; }
    
    public DateTime? RegistrationDate { get; set; }
    
    public GymPass? GymPass { get; set; }
}