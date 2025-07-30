using GymlioAPI.DTO;

namespace GymlioAPI.Services.Abstractions;

public interface IAuthenticationService
{
    Task<AuthModel> RegisterUserAsync(SignUpModel model);
    
    Task<AuthModel> LoginUserAsync(SignInModel model);
}