using Battleship.DTO;

namespace Battleship.Services.Abstractions;

public interface IUserService
{
    Task<AuthModel> RegisterUserAsync(SignUpModel model);
    
    Task<AuthModel> LoginUserAsync(SignInModel model);
}