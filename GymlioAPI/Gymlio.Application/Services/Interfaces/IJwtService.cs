namespace Gymlio.Application.Services.Interfaces;

public interface IJwtService
{
    public string GenerateJwtToken(string userId, string username);
}