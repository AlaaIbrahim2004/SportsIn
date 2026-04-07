using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities.Advertisements;

namespace SportsInDAL.Data.Configurations.Advertisements
{
    public class AdTargetAudienceConfiguration : IEntityTypeConfiguration<AdTargetAudience>
    {
        public void Configure(EntityTypeBuilder<AdTargetAudience> builder)
        {
            builder.HasKey(t => t.Id);
            builder.HasQueryFilter(t => !t.IsDeleted);

            builder.Property(t => t.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            // ضمان عدم تكرار نفس نوع الجمهور لنفس الإعلان
            builder.HasIndex(t => new { t.AdvertisementId, t.Audience })
                   .IsUnique()
                   .HasDatabaseName("UX_Ad_Target_Audience");

            builder.HasOne(t => t.Advertisement)
                   .WithMany(a => a.TargetAudiences)
                   .HasForeignKey(t => t.AdvertisementId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
