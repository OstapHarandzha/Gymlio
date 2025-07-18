using GymlioAPI.Data;
using GymlioAPI.DTO;
using GymlioAPI.Exceptions;
using GymlioAPI.Models;
using GymlioAPI.Services.Abstractions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GymlioAPI.Services.Implementations;

public class UserService(
    UserManager<ApplicationUser> userManager,
    IJwtService jwtService,
    IHttpContextAccessor contextAccessor,
    ApplicationDbContext dbContext) : IUserService
{   
    public async Task<AuthModel> RegisterUserAsync(SignUpModel model)
    {
        var applicationUser = new ApplicationUser
        {
            UserName = model.Username,
            Email = model.Email,
            FirstName = model.FirstName,
            LastName = model.LastName,
            RegistrationDate = DateTime.UtcNow,
            GymPass = null
        };
        
        var result = await userManager.CreateAsync(applicationUser, model.Password);
        
        if (!result.Succeeded)
        {
            throw new RegisterFailedException(
                string.Join(",", 
                    result.Errors.Select(x => x.Description)));
        }

        return new AuthModel
        {
            AccessToken = jwtService.GenerateJwtToken(applicationUser.Id, applicationUser.UserName)
        };
    }

    public async Task<AuthModel> LoginUserAsync(SignInModel model)
    {
        var applicationUser = await dbContext.Users.FirstOrDefaultAsync(u => u.UserName == model.UserName);
        if (applicationUser == null)
        {
            throw new SignInFailedException("User not found");
        }
        var isPasswordValid = await userManager.CheckPasswordAsync(applicationUser, model.Password);
        
        if (!isPasswordValid)
        {
            throw new SignInFailedException("Invalid password");
        }
        
        return new AuthModel
        {
            AccessToken = jwtService.GenerateJwtToken(applicationUser.Id, applicationUser.UserName!)
        };
    }
}