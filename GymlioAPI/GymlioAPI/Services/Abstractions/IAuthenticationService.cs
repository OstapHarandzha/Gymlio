using GymlioAPI.DTO;

namespace GymlioAPI.Services.Abstractions;

public interface IAuthenticationService
{
    Task<AuthModel> RegisterUserAsync(SignUpModel model, CancellationToken ct);
    
    Task<AuthModel> LoginUserAsync(SignInModel model, CancellationToken ct);
}