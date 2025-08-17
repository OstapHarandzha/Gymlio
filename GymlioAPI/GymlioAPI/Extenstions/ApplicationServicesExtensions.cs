using GymlioAPI.Repositories.Abstractions;
using GymlioAPI.Repositories.Implementations;
using GymlioAPI.Services.Abstractions;
using GymlioAPI.Services.Implementations;

namespace GymlioAPI.Extenstions;

public static class ApplicationServicesExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IMembershipRepository, MembershipRepository>();
        services.AddScoped<IMembershipService, MembershipService>();
        
        return services;
    }
}