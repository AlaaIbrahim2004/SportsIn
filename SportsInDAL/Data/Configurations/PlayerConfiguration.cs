using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities;

namespace SportsInDAL.Data.Configurations
{
    public class PlayerConfiguration : IEntityTypeConfiguration<Player>
    {
        public void Configure(EntityTypeBuilder<Player> builder)
        {
            builder.HasOne(c => c.ApplicationUser)
                   .WithOne(u => u.PlayerProfile)
                   .HasForeignKey<Player>(c => c.AppUserId)
                   .IsRequired();

        }
    }
}