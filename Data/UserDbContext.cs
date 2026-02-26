using JWTAuthDotNet9.Entitites;
using Microsoft.EntityFrameworkCore;

namespace JWTAuthDotNet9.Data
{
    public class UserDbContext(DbContextOptions<UserDbContext> options):DbContext(options)
    {
        public DbSet<User> Users { get; set; }
    }
}
