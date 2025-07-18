using Microsoft.AspNetCore.Identity;

namespace GymlioAPI.Models;

public class ApplicationUser : IdentityUser<int>
{
    public string? FirstName { get; set; }
    
    public string? LastName { get; set; }
    
    public DateTime? RegistrationDate { get; set; }
    
    public GymPass? GymPass { get; set; }
}