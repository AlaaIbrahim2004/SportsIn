using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities.Courses;

namespace SportsInDAL.Data.Configurations.Courses
{
    public class UserLessonProgressConfiguration : IEntityTypeConfiguration<UserLessonProgress>
    {
        public void Configure(EntityTypeBuilder<UserLessonProgress> builder)
        {
            builder.HasKey(p => p.Id);

            // Apply soft delete filter
            builder.HasQueryFilter(e => !e.IsDeleted);

            builder.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            builder.Property(p => p.VideoZoomScale).HasDefaultValue(1.0);
            builder.Property(p => p.LastWatchedAt).HasDefaultValueSql("GETUTCDATE()");

            // Relationships
            builder.HasOne(p => p.AppUser)
                   .WithMany()
                   .HasForeignKey(p => p.AppUserId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(p => p.Lesson)
                   .WithMany(l => l.UserProgresses)
                   .HasForeignKey(p => p.LessonId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
