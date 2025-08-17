using GymlioAPI.DTO;
using GymlioAPI.Services.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace GymlioAPI.Extenstions.Routes;

public static class AuthRoutes
{
    public const string SignUpRoute = "/sign-up";
    public const string SignInRoute = "/sign-in";
    
    public static void MapAuthRoutes(this WebApplication app)
    {
        app.MapPost(SignUpRoute, ([FromServices] IAuthenticationService authenticationService,
            [FromBody] SignUpModel model, CancellationToken ct) => authenticationService.RegisterUserAsync(model, ct));
        
        app.MapPost(SignInRoute, ([FromServices] IAuthenticationService authenticationService,
            [FromBody] SignInModel model, CancellationToken ct) => authenticationService.LoginUserAsync(model, ct));
    }
}