using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities.Posts;

namespace SportsInDAL.Data.Configurations.Posts
{
    public class UserPostProgressConfiguration : IEntityTypeConfiguration<UserPostProgress>
    {
        public void Configure(EntityTypeBuilder<UserPostProgress> builder)
        {
            builder.HasKey(p => p.Id);
            builder.HasQueryFilter(p => !p.IsDeleted);

            builder.Property(p => p.CreatedAt)
                  .IsRequired()
                  .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(p => p.VideoZoomScale).HasDefaultValue(1.0);
            builder.Property(p => p.LastWatchedAt).HasDefaultValueSql("GETUTCDATE()");



            builder.HasIndex(p => new { p.PostId, p.AppUserId })
                   .IsUnique()
                   .HasDatabaseName("UX_User_Post_Progress_Lookup");

            builder.HasOne(p => p.Post)
                   .WithMany(a => a.UserProgress)
                   .HasForeignKey(p => p.PostId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(p => p.AppUser)
                   .WithMany(a => a.PostProgresses)
                   .HasForeignKey(p => p.AppUserId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
