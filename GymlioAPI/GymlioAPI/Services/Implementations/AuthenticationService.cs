using GymlioAPI.Data;
using GymlioAPI.DTO;
using GymlioAPI.Exceptions;
using GymlioAPI.Models;
using GymlioAPI.Services.Abstractions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GymlioAPI.Services.Implementations;

public class AuthenticationService(
    UserManager<User> userManager,
    IJwtService jwtService) : IAuthenticationService
{
    public async Task<AuthModel> RegisterUserAsync(SignUpModel model, CancellationToken ct)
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
            throw new SignUpFailedException($"Registration failed. Id: {user.Id}. Requested at: {DateTime.UtcNow}");

        return new AuthModel
        {
            Token = jwtService.GenerateJwtToken(user.Id, user.UserName),
        };
    }

    public async Task<AuthModel> LoginUserAsync(SignInModel model, CancellationToken ct)
    {
        var user = await userManager.FindByNameAsync(model.Username);
        
        if (user == null)
            throw new SignInFailedException($"User not found. Username: {model.Username}. Requested at: {DateTime.UtcNow}");
        
        var isPasswordValid = await userManager.CheckPasswordAsync(user, model.Password);
        if (!isPasswordValid)
            throw new SignInFailedException($"Invalid password. Id: {user.Id}. Requested at: {DateTime.UtcNow}");

        return new AuthModel
        {
            Token = jwtService.GenerateJwtToken(user.Id, user.UserName!)
        }; 
    }
}