using Gymlio.Application.DTOs;

namespace Gymlio.Application.Services.Interfaces;

public interface IAuthenticationService
{
    Task<AuthModel> RegisterUserAsync(SignUpModel model, CancellationToken ct);
    
    Task<AuthModel> LoginUserAsync(SignInModel model, CancellationToken ct);
}