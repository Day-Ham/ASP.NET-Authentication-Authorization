using JWTAuthDotNet9.Entitites;
using JWTAuthDotNet9.Models;

namespace JWTAuthDotNet9.Servicies
{
    public interface IDonationService
    {
        Task<DonationRecord?> RegisterAsync(UserDTO request);
    }
}
