using Microsoft.AspNetCore.Identity;

namespace Battleship.Models;

public class User : IdentityUser
{
    public DateTime? RegistrationDate { get; set; }
}