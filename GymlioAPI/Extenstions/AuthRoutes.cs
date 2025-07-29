using Battleship.DTO;
using Battleship.Services.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace Battleship.Extenstions;

public static class AuthRoutes
{
    public static void MapAuthRoutes(this WebApplication app)
    {
        app.MapPost("/sign-up", ([FromServices] IUserService userService,
            [FromBody] SignUpModel model) => userService.RegisterUserAsync(model));
        
        app.MapPost("/sign-in", ([FromServices] IUserService userService,
            [FromBody] SignInModel model) => userService.LoginUserAsync(model));
    }
}