using JWTAuthDotNet9.Data;
using JWTAuthDotNet9.Entitites;
using JWTAuthDotNet9.Models;

namespace JWTAuthDotNet9.Servicies
{
    public class DonationService(DonationDbContext context) : IDonationService
    {
        public Task<DonationRecord?> GetDonationRecord(DonationDTO request)
        {
            throw new NotImplementedException();
        }

        public async Task<DonationRecord?> RecordDonation(DonationDTO request)
        {
            var newDonationRecord = new DonationRecord();
            newDonationRecord.BloodType = request.BloodType;
            newDonationRecord.Amount = request.Amount;
            newDonationRecord.Date = request.Date;
            newDonationRecord.LocationOfDonation = request.LocationOfDonation;

            context.Add(newDonationRecord);
            await context.SaveChangesAsync();
            return newDonationRecord;
        }
    }
}
