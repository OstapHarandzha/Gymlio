using GymlioAPI.Services.Abstractions;
using GymlioAPI.Services.Implementations;

namespace GymlioAPI.Extenstions;

public static class ApplicationServicesExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IJwtService, JwtService>();
        
        return services;
    }
}