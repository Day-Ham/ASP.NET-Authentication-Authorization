using JWTAuthDotNet9.Entitites;
using Microsoft.EntityFrameworkCore;

namespace JWTAuthDotNet9.Data
{
    public class DonationDbContext(DbContextOptions<DonationDbContext> options): DbContext(options)
    {
        public DbSet<DonationRecord> DonationRecords { get; set; }
    }
}
