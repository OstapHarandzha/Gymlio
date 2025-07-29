using GymlioAPI.Data;
using GymlioAPI.DTO;
using GymlioAPI.Exceptions;
using GymlioAPI.Models;
using GymlioAPI.Services.Abstractions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GymlioAPI.Services.Implementations;

public class UserService(
    UserManager<User> userManager,
    IJwtService jwtService,
    ApplicationDbContext dbContext) : IUserService
{
    public async Task<AuthModel> RegisterUserAsync(SignUpModel model)
    {
        var user = new User
        {
            FirstName = model.FirstName,
            LastName = model.LastName,
            UserName = model.Username,
            Email = model.Email,
            RegistrationDate = DateTime.UtcNow
        };
        
        var result = await userManager.CreateAsync(user, model.Password);
        
        if (!result.Succeeded) 
            throw new SignUpFailedException("Registration failed");

        return new AuthModel
        {
            Token = jwtService.GenerateJwtToken(user.Id, user.UserName),
        };
    }

    public async Task<AuthModel> LoginUserAsync(SignInModel model)
    {
        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.UserName == model.Username);
        if (user == null)
            throw new SignInFailedException("User not found");
        
        var isPasswordValid = await userManager.CheckPasswordAsync(user, model.Password);
        if (!isPasswordValid)
            throw new SignInFailedException("Invalid password");

        return new AuthModel
        {
            Token = jwtService.GenerateJwtToken(user.Id, user.UserName!)
        }; 
    }
}