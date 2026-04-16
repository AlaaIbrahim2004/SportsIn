using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities.Advertisements;

namespace SportsInDAL.Data.Configurations.Advertisements
{
    public class AdLikeConfiguration : IEntityTypeConfiguration<AdLike>
    {
        public void Configure(EntityTypeBuilder<AdLike> builder)
        {
            builder.HasKey(l => l.Id);
            builder.HasQueryFilter(l => !l.IsDeleted);

            builder.Property(l => l.CreatedAt)
                  .IsRequired()
                  .HasDefaultValueSql("GETUTCDATE()");

            // Relationships
            builder.HasOne(l => l.Advertisement)
                   .WithMany(a => a.Likes)
                   .HasForeignKey(l => l.AdvertisementId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(l => l.AppUser)
                   .WithMany()
                   .HasForeignKey(l => l.AppUserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(l => new { l.AdvertisementId, l.AppUserId })
                   .IsUnique()
                   .HasDatabaseName("UX_Ad_User_Like");
        }
    }
}
