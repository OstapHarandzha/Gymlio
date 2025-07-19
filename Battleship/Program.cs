using Battleship.DTO;
using Battleship.Extenstions;
using Battleship.Services.Abstractions;
using Battleship.Services.Implementations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Battleship;

public class Program
{
    public static void Main(string[] args)
    {
        //1. Got the builder
        var builder = WebApplication.CreateBuilder(args);
        
        //2. Services
        builder.Services
            .AddPersistance(builder.Configuration)
            .AddAuth(builder.Configuration)
            .AddApplicationServices();
        
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        
        //3. Build the app
        var app = builder.Build();

        //4. Configuration HTTP pipeline (Middleware)
        app.UseSwagger();
        app.UseSwaggerUI();
        
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapPost("/sign-up", ([FromServices] IUserService userService,
            [FromBody] SignUpModel model) => userService.RegisterUserAsync(model));
        
        app.MapPost("/sign-in", ([FromServices] IUserService userService,
            [FromBody] SignInModel model) => userService.LoginUserAsync(model));
        
        app.MapGet("/", () => "Hello World!").RequireAuthorization();
        

        //5. Run the app
        app.Run();
    }
}