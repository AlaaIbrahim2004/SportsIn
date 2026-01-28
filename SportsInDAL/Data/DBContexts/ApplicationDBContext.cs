using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SportsInDAL.Data.Entities;
using System.Reflection;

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
        public DbSet<SportTypeEntity> SportTypes { get; set; }
        public DbSet<ClubSportType> ClubSportTypes { get; set; }
        public DbSet<CoachCertification> CoachCertification { get; set; }
        public DbSet<Certification> Certifications { get; set; }
        public DbSet<Opportunity> Opportunities { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }


    }
}
