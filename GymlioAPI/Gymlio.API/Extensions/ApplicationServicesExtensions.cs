using Gymlio.Application.Services.Implementations;
using Gymlio.Application.Services.Interfaces;
using Gymlio.Domain.Interfaces;
using Gymlio.Infrastructure.Persistence;

namespace Gymlio.API.Extensions;

public static class ApplicationServicesExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        
        // Register application services
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IMembershipService, MembershipService>();
        
        return services;
    }
}