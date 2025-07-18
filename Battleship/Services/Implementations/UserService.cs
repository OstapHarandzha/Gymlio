using Battleship.DTO;
using Battleship.Models;
using Battleship.Services.Abstractions;
using Microsoft.AspNetCore.Identity;

namespace Battleship.Services.Implementations;

public class UserService(
    UserManager<User> userManager) : IUserService
{
    public async Task<AuthModel> RegisterUserAsync(SignUpModel model)
    {
        var user = new User
        {
            UserName = model.Username,
            Email = model.Email,
            RegistrationDate = DateTime.UtcNow
        };
        
        var result = await userManager.CreateAsync(user, model.Password);

        return new AuthModel
        {
            Token = "token",
        };
    }
}