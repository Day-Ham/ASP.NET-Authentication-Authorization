using System.ComponentModel.DataAnnotations;

namespace JWTAuthDotNet9.Entitites
{
    public class DonationRecord
    {
        [Key]
        public Guid Id { get; set; }
        public string BloodType { get; set; } = string.Empty;
        public float Amount { get; set; }
        public DateTime Date { get; set; }
        public string LocationOfDonation { get; set; } = string.Empty;
        public string NameOfStaff { get; set; }=string.Empty;
    }
}
