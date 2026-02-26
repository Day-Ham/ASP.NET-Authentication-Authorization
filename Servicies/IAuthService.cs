using JWTAuthDotNet9.Models;
using JWTAuthDotNet9.Entitites;

namespace JWTAuthDotNet9.Servicies
{
    public interface IAuthService
    {
        Task<User?> RegisterAsync(UserDTO request);
        Task<string?> LoginAsync(UserDTO request);
    }
}
