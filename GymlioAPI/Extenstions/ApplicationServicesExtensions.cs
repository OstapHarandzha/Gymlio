using GymlioAPI.Services.Abstractions;
using GymlioAPI.Services.Implementations;

namespace GymlioAPI.Extenstions;

public static class ApplicationServicesExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<IJwtService, JwtService>();
        
        return services;
    }
}