using GymlioAPI.Extenstions;
using GymlioAPI.Extenstions.Routes;

namespace GymlioAPI;

public class Program
{
    public static async Task Main(string[] args)
    {
        //1. Got the builder
        var builder = WebApplication.CreateBuilder(args);
        
        //2. Services
        builder.Services
            .AddPersistance(builder.Configuration)
            .AddAuth(builder.Configuration)
            .AddApplicationServices();

        await builder.Services.ApplyMigrationsAsync();
        
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        
        //3. Build the app
        var app = builder.Build();

        //4. Configuration HTTP pipeline (Middleware)
        app.UseSwagger();
        app.UseSwaggerUI();
        
        app.UseAuthentication();
        app.UseAuthorization();
        
        app.MapAuthRoutes();
        app.MapApiRoutes();
        app.MapMembershipRoutes();

        //5. Run the app
        app.Run();
    }
}