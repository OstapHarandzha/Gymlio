using Gymlio.Application.DTOs;
using Gymlio.Application.Exceptions;
using Gymlio.Application.Services.Implementations;
using Gymlio.Application.Services.Interfaces;
using Gymlio.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using NSubstitute;

namespace Gymlio.Tests.Application;

public class AuthenticationServiceTests
{
    private const string AccessToken = "access_token";
    private const string FirstName = "Test";
    private const string LastName = "User";
    private const string UserName = "amaBatman";
    private const string Password = "Password1!";
    private const string Email = "test@gmail.com";
    private const string UserNotFoundExceptionMessage = "User not found";
    private const string InvalidPasswordExceptionMessage = "Invalid password";
    
    [Fact]
    public async Task RegisterUserAsync_SuccessfulRegister_ReturnsToken()
    {
        // Arrange
        var userManager = GetUserManager<User>();
        userManager
            .CreateAsync(
                Arg.Is<User>(u =>
                    u.UserName == UserName &&
                    u.FirstName == FirstName &&
                    u.LastName == LastName &&
                    u.Email == Email),
                Arg.Is<string>(s => s == Password))
            .Returns(IdentityResult.Success);
        
        var jwtService = Substitute.For<IJwtService>();
        jwtService
            .GenerateJwtToken(Arg.Any<string>(), Arg.Any<string>())
            .Returns(AccessToken);

        var authenticationService = new AuthenticationService(userManager, jwtService);

        // Act
        var response = await authenticationService.RegisterUserAsync(new SignUpModel
        {
            FirstName = FirstName,
            LastName = LastName,
            Username = UserName,
            Password = Password,
            Email = Email
        }, CancellationToken.None);

        // Assert
        Assert.Equal(AccessToken, response.Token);
        await userManager.Received(1).CreateAsync(Arg.Any<User>(), Password);
        jwtService.Received(1).GenerateJwtToken(Arg.Any<string>(), UserName);
    }
    
    [Fact]
    public async Task RegisterUserAsync_FailedRegister_ThrowsException()
    {
        // Arrange
        var userManager = GetUserManager<User>();
        userManager
            .CreateAsync(
                Arg.Is<User>(u =>
                    u.UserName == UserName &&
                    u.FirstName == FirstName &&
                    u.LastName == LastName &&
                    u.Email == Email),
                Arg.Is<string>(s => s == Password))
            .Returns(IdentityResult.Failed(new IdentityError()));

        var jwtService = Substitute.For<IJwtService>();
        var authenticationService = new AuthenticationService(userManager, jwtService);

        // Act & Assert
        await Assert.ThrowsAsync<SignUpFailedException>(async () => await authenticationService.RegisterUserAsync(
            new SignUpModel
            {
                FirstName = FirstName,
                LastName = LastName,
                Username = UserName,
                Password = Password,
                Email = Email
            }, CancellationToken.None));
            
        await userManager.Received(1).CreateAsync(Arg.Any<User>(), Password);
        jwtService.DidNotReceive().GenerateJwtToken(Arg.Any<string>(), Arg.Any<string>());
    }
    
    [Fact]
    public async Task LoginUserAsync_SuccessfulLogin_ReturnsToken()
    {
        // Arrange
        var user = new User { UserName = UserName };
        var userManager = GetUserManager<User>();
        userManager
            .FindByNameAsync(UserName)
            .Returns(user);
        userManager
            .CheckPasswordAsync(Arg.Is<User>(u => u.UserName == UserName), 
                Arg.Is<string>(s => s == Password))
            .Returns(true);
        
        var jwtService = Substitute.For<IJwtService>();
        jwtService
            .GenerateJwtToken(Arg.Any<string>(), Arg.Any<string>())
            .Returns(AccessToken);

        var authenticationService = new AuthenticationService(userManager, jwtService);

        // Act
        var response = await authenticationService.LoginUserAsync(new SignInModel
        {
            Username = UserName,
            Password = Password,
        }, CancellationToken.None);

        // Assert
        Assert.Equal(AccessToken, response.Token);
        await userManager.Received(1).FindByNameAsync(UserName);
        await userManager.Received(1).CheckPasswordAsync(user, Password);
        jwtService.Received(1).GenerateJwtToken(Arg.Any<string>(), UserName);
    }
    
    [Fact]
    public async Task LoginUserAsync_FailedLogin_ThrowsException_IfUserNotFound()
    {
        // Arrange
        var userManager = GetUserManager<User>();
        userManager
            .FindByNameAsync(UserName)
            .Returns((User)null!);

        var jwtService = Substitute.For<IJwtService>();
        var authenticationService = new AuthenticationService(userManager, jwtService);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<SignInFailedException>(async () =>
            await authenticationService.LoginUserAsync(new SignInModel
            {
                Username = UserName,
                Password = Password,
            }, CancellationToken.None));
            
        Assert.StartsWith(UserNotFoundExceptionMessage, exception.Message);
        await userManager.Received(1).FindByNameAsync(UserName);
        await userManager.DidNotReceive().CheckPasswordAsync(Arg.Any<User>(), Arg.Any<string>());
        jwtService.DidNotReceive().GenerateJwtToken(Arg.Any<string>(), Arg.Any<string>());
    }
    
    [Fact]
    public async Task LoginUserAsync_FailedLogin_ThrowsException_IfInvalidPassword()
    {
        // Arrange
        var user = new User { UserName = UserName, PasswordHash = Password };
        var userManager = GetUserManager<User>();
        userManager
            .FindByNameAsync(UserName)
            .Returns(user);
        userManager
            .CheckPasswordAsync(Arg.Is<User>(u => u.UserName == UserName), 
                Arg.Is<string>(s => s == Password))
            .Returns(false);

        var jwtService = Substitute.For<IJwtService>();
        var authenticationService = new AuthenticationService(userManager, jwtService);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<SignInFailedException>(async () =>
            await authenticationService.LoginUserAsync(new SignInModel
            {
                Username = UserName,
                Password = Password,
            }, CancellationToken.None));
            
        Assert.StartsWith(InvalidPasswordExceptionMessage, exception.Message);
        await userManager.Received(1).FindByNameAsync(UserName);
        await userManager.Received(1).CheckPasswordAsync(user, Password);
        jwtService.DidNotReceive().GenerateJwtToken(Arg.Any<string>(), Arg.Any<string>());
    }
    


    private static UserManager<TUser> GetUserManager<TUser>()
        where TUser : class
    {
        var store = Substitute.For<IUserStore<TUser>>();
        var passwordHasher = Substitute.For<IPasswordHasher<TUser>>();
        var userValidators = new List<IUserValidator<TUser>> { new UserValidator<TUser>() };
        var passwordValidators = new List<IPasswordValidator<TUser>> { new PasswordValidator<TUser>() };
        
        var userManager = Substitute.For<UserManager<TUser>>(
            store, null, passwordHasher, userValidators, passwordValidators, null, null, null, null);
        return userManager;
    }
}