namespace JWTAuthDotNet9.Models
{
    public class DonationDTO
    {
        public string BloodType { get; set; } = string.Empty;
        public float Amount { get; set; }
        public DateTime Date { get; set; }
        public string LocationOfDonation { get; set; } = string.Empty;

    }
}
 