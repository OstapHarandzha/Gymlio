using GymlioAPI.DTO;
using GymlioAPI.Models;

namespace GymlioAPI.Services.Abstractions;

public interface IUserService
{
    Task<AuthModel> RegisterUserAsync(SignUpModel model);

    Task<AuthModel> LoginUserAsync(SignInModel model);
}