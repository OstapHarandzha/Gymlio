using GymlioAPI.DTO;
using GymlioAPI.Extensions;
using GymlioAPI.Services.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace GymlioAPI;

public class Program
{
    public static void Main(string[] args)
    {
        //1. We create the builder
        var builder = WebApplication.CreateBuilder(args);
        
        //2. We add services
        builder.Services
            .AddPersistence(builder.Configuration)
            .AddAuth(builder.Configuration)
            .AddApplicationServices();
        
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        //3. We build the app
        var app = builder.Build();

        //4. We configure the HTTP request pipeline (Middleware)
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapPost("/sign-up", ([FromServices] IUserService userService,
            [FromBody] SignUpModel model) => userService.RegisterUserAsync(model));
        
        app.MapPost("/sign-in", ([FromServices] IUserService userService,
            [FromBody] SignInModel model) => userService.LoginUserAsync(model));

        app.MapGet("/hello", () => "Hello World")
            .RequireAuthorization();
        
        //5. We run the app
        app.Run();
    }
}