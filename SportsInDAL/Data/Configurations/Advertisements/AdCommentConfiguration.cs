using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities.Advertisements;

namespace SportsInDAL.Data.Configurations.Advertisements
{
    public class AdCommentConfiguration : IEntityTypeConfiguration<AdComment>
    {
        public void Configure(EntityTypeBuilder<AdComment> builder)
        {
            builder.HasKey(c => c.Id);
            builder.HasQueryFilter(c => !c.IsDeleted);

            builder.Property(c => c.Text).IsRequired().HasMaxLength(500);

            builder.Property(c => c.CreatedAt)
                  .IsRequired()
                  .HasDefaultValueSql("GETUTCDATE()");

            // 4. Relationships
            builder.HasOne(c => c.Advertisement)
                   .WithMany(a => a.Comments)
                   .HasForeignKey(c => c.AdvertisementId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(c => c.AppUser)
                   .WithMany()
                   .HasForeignKey(c => c.AppUserId)
                   .OnDelete(DeleteBehavior.Restrict);

            // 5. Strategic Indexing
            builder.HasIndex(c => c.AdvertisementId)
                   .HasDatabaseName("IX_Comment_AdvertisementId_Lookup");

            builder.HasIndex(c => c.CreatedAt)
                   .HasDatabaseName("IX_ADComment_Latest");
        }
    }
}
