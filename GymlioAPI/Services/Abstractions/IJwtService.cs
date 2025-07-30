namespace GymlioAPI.Services.Abstractions;

public interface IJwtService
{
    public string GenerateJwtToken(string userId, string username);
}