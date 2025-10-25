using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SportsInDAL.Data.Entities;

namespace SportsInDAL.Data.DBContexts
{
    public class ApplicationDBContext : IdentityDbContext<AppUser>
    {
        public ApplicationDBContext(DbContextOptions options) : base(options)
        {

        }
        public DbSet<Club> Clubs { get; set; }
        public DbSet<Coach> Coaches { get; set; }
        public DbSet<Institute> Institutes { get; set; }
        public DbSet<Player> Players { get; set; }
        public DbSet<Scout> Scouts { get; set; }


    }
}
