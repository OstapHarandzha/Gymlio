namespace GymlioAPI.Services.Abstractions;

public interface IJwtService
{
    public string GenerateJwtToken(int userId, string userName);
}