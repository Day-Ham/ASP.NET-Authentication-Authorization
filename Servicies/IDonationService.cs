using JWTAuthDotNet9.Entitites;
using JWTAuthDotNet9.Models;

namespace JWTAuthDotNet9.Servicies
{
    public interface IDonationService
    {
        Task<DonationRecord?> RecordDonation(DonationDTO request);
        Task<DonationRecord?> GetDonationRecord(DonationDTO request);
    }
}
