using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities.Courses;

namespace SportsInDAL.Data.Configurations.Courses
{
    public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            builder.HasKey(e => e.Id);

            // Apply soft delete filter
            builder.HasQueryFilter(e => !e.IsDeleted);

            builder.Property(e => e.PricePaid).HasColumnType("decimal(18,2)");

            builder.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            // (Unique Constraint)
            builder.HasIndex(e => new { e.AppUserId, e.CourseId }).IsUnique();

            builder.HasOne(e => e.AppUser)
                .WithMany(u => u.EnrolledCourses)
                .HasForeignKey(e => e.AppUserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(e => e.Course)
                   .WithMany(c => c.Enrollments)
                   .HasForeignKey(e => e.CourseId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
