using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities;

namespace SportsInDAL.Data.Configurations
{
    public class ClubSportTypeConfiguration : IEntityTypeConfiguration<ClubSportType>
    {
        public void Configure(EntityTypeBuilder<ClubSportType> builder)
        {
            builder.HasKey(cs => new { cs.ClubId, cs.SportTypeId });

            builder.HasOne(cs => cs.Club)
                   .WithMany(c => c.ClubSportTypes)
                   .HasForeignKey(cs => cs.ClubId);

            builder.HasOne(cs => cs.SportType)
                   .WithMany(s => s.ClubSportTypes)
                   .HasForeignKey(cs => cs.SportTypeId);
        }
    }
}