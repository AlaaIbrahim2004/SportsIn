using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities;

namespace SportsInDAL.Data.Configurations
{
    public class ScoutConfiguration : IEntityTypeConfiguration<Scout>
    {
        public void Configure(EntityTypeBuilder<Scout> builder)
        {
            builder.HasOne(c => c.ApplicationUser)
                   .WithOne(u => u.ScoutProfile)
                   .HasForeignKey<Scout>(c => c.AppUserId)
                   .IsRequired();

        }
    }
}