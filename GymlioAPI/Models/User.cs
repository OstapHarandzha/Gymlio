using Microsoft.AspNetCore.Identity;

namespace GymlioAPI.Models;

public class User : IdentityUser
{
    public DateTime? RegistrationDate { get; set; }
}