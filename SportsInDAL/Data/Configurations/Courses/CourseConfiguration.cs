using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SportsInDAL.Data.Configurations.Courses
{
    public class CourseConfiguration : IEntityTypeConfiguration<SportsInDAL.Data.Entities.Courses.Course>
    {
        public void Configure(EntityTypeBuilder<SportsInDAL.Data.Entities.Courses.Course> builder)
        {

            builder.HasKey(c => c.Id);

            builder.HasQueryFilter(c => !c.IsDeleted); // Soft Delete

            builder.Property(c => c.Title).IsRequired().HasMaxLength(200);

            builder.Property(c => c.Description).IsRequired().HasMaxLength(1500);


            builder.Property(c => c.Price)
                   .HasColumnType("decimal(18,2)");

            builder.Property(c => c.CreatedAt)
                   .IsRequired()
                   .HasDefaultValueSql("GETUTCDATE()");

            // Relationships
            builder.HasOne(c => c.AppUser)
                   .WithMany(u => u.CreatedCourses)
                   .HasForeignKey(c => c.AppUserId)
                   .OnDelete(DeleteBehavior.Restrict);


            builder.HasOne(c => c.SportType)
                  .WithMany()
                  .HasForeignKey(o => o.SportTypeId)
                  .OnDelete(DeleteBehavior.Restrict);


            // Indexes
            builder.HasIndex(c => c.Title)
                   .HasDatabaseName("IX_Course_Title_Search");

            builder.HasIndex(c => c.SportTypeId)
                   .HasDatabaseName("IX_Course_SportTypeId_Search");


            builder.HasIndex(c => c.CreatedAt)
                  .HasDatabaseName("IX_Course_CreatedAt_Sort");


            // Database Level Check Constraints (Data Integrity)
            builder.ToTable(t =>
            {
                // Ensure Title is not just whitespace (Min length of 1 actual character)
                t.HasCheckConstraint("CK_Course_Title_NotEmpty", "LEN(TRIM([Title])) > 0");

                t.HasCheckConstraint("CK_Course_Price_NonNegative", "[Price] >= 0");

                // Ensure SportTypeId is a valid positive ID
                t.HasCheckConstraint("CK_Course_SportTypeId_Positive", "[SportTypeId] > 0");

            });

        }

    }
}
