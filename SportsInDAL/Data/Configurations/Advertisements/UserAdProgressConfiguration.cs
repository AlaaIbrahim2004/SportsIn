using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities.Advertisements;

namespace SportsInDAL.Data.Configurations.Advertisements
{
    public class UserAdProgressConfiguration : IEntityTypeConfiguration<UserAdProgress>
    {
        public void Configure(EntityTypeBuilder<UserAdProgress> builder)
        {
            builder.HasKey(p => p.Id);
            builder.HasQueryFilter(p => !p.IsDeleted);

            builder.Property(p => p.VideoZoomScale).HasDefaultValue(1.0);
            builder.Property(p => p.LastWatchedAt).HasDefaultValueSql("GETUTCDATE()");

            builder.Property(p => p.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            builder.HasOne(p => p.Advertisement)
                   .WithMany(a => a.UserProgress)
                   .HasForeignKey(p => p.AdvertisementId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(p => p.AppUser)
                   .WithMany(u => u.AdProgresses)
                   .HasForeignKey(p => p.AppUserId)
                   .OnDelete(DeleteBehavior.NoAction);

            // منع تكرار سجل التقدم لنفس المستخدم على نفس الإعلان
            builder.HasIndex(p => new { p.AdvertisementId, p.AppUserId })
                   .IsUnique()
                   .HasDatabaseName("UX_User_Ad_Progress_Lookup");
        }
    }
}
