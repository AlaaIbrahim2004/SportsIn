using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities.Courses;

namespace SportsInDAL.Data.Configurations.Courses
{
    public class LessonConfiguration : IEntityTypeConfiguration<Lesson>
    {
        public void Configure(EntityTypeBuilder<Lesson> builder)
        {
            builder.HasKey(l => l.Id);

            builder.HasQueryFilter(l => !l.IsDeleted);

            builder.Property(l => l.Title)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(l => l.VideoUrl)
                   .IsRequired();

            builder.Property(l => l.Duration)
                  .IsRequired();

            builder.Property(l => l.Order)
                   .IsRequired();

            builder.Property(l => l.CreatedAt)
                 .IsRequired()
                 .HasDefaultValueSql("GETUTCDATE()");


            // Relationship
            builder.HasOne(l => l.Course)
                   .WithMany(c => c.Lessons)
                   .HasForeignKey(l => l.CourseId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.ToTable(t => t.HasCheckConstraint("CK_Lesson_Order_Positive", "[Order] >= 0"));
        }
    }
}
