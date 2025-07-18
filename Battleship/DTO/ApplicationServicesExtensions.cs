using Battleship.Services.Abstractions;
using Battleship.Services.Implementations;

namespace Battleship.DTO;

public static class ApplicationServicesExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        
        return services;
    }
}