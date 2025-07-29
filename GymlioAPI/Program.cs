using GymlioAPI.Extenstions;

namespace GymlioAPI;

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
        
        app.MapAuthRoutes();
        app.MapApiRoutes();

        //5. Run the app
        app.Run();
    }
}