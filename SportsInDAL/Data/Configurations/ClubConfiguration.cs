using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities;

namespace SportsInDAL.Data.Configurations
{
    public class ClubConfiguration : IEntityTypeConfiguration<Club>
    {
        public void Configure(EntityTypeBuilder<Club> builder)
        {
            builder.HasOne(c => c.ApplicationUser)
                   .WithOne(u => u.ClubProfile)
                   .HasForeignKey<Club>(c => c.AppUserId)
                   .IsRequired();

        }
    }
}