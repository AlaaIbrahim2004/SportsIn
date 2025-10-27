using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities;

namespace SportsInDAL.Data.Configurations
{
    public class CoachConfiguration : IEntityTypeConfiguration<Coach>
    {
        public void Configure(EntityTypeBuilder<Coach> builder)
        {
            builder.HasOne(c => c.ApplicationUser)
                   .WithOne(u => u.CoachProfile)
                   .HasForeignKey<Coach>(c => c.AppUserId)
                   .IsRequired();
            builder.Property(X => X.Specialist)
                .IsRequired(false);

        }
    }
}