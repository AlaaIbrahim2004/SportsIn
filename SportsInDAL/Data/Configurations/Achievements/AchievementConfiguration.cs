using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities.Achievements;

namespace SportsInDAL.Data.Configurations.Achievements
{
    public class AchievementConfiguration : IEntityTypeConfiguration<Achievement>
    {
        public void Configure(EntityTypeBuilder<Achievement> builder)
        {
            // Primary Key
            builder.HasKey(a => a.Id);

            // Property Configurations
            builder.HasQueryFilter(p => !p.IsDeleted); // Soft Delete Filter

            builder.Property(a => a.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(a => a.Description)
                .IsRequired()
                .HasMaxLength(700);

            builder.Property(a => a.AchievementDate)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(a => a.CreatedAt)
                 .IsRequired()
                 .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(a => a.UpdatedAt)
                 .IsRequired(false);

            builder.Property(a => a.DeletedAt)
                   .IsRequired(false);

            builder.Property(a => a.IsDeleted)
                  .HasDefaultValue(false);

            // Relationships
            builder.HasOne(a => a.AppUser)
                   .WithMany(u => u.Achievements)
                   .HasForeignKey(a => a.AppUserId)
                   .OnDelete(DeleteBehavior.Cascade);


            // Strategic Indexing (Performance Tuning)
            builder.HasIndex(a => a.Title)
                   .HasDatabaseName("IX_Achievement_Title_Search");

            builder.HasIndex(a => a.AchievementDate)
                   .HasDatabaseName("IX_Achievement_AchievementDate_Sort");


            // Database Level Check Constraints (Data Integrity)
            builder.ToTable(t =>
            {
                // Ensure Title is not just whitespace (Min length of 1 actual character)
                t.HasCheckConstraint("CK_Achievement_Title_NotEmpty", "LEN(TRIM([Title])) > 0");

            });
        }
    }
}
