using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities.Posts;

namespace SportsInDAL.Data.Configurations.Posts
{
    public class PostConfiguration : IEntityTypeConfiguration<Post>
    {
        public void Configure(EntityTypeBuilder<Post> builder)
        {
            // 1. Primary Key
            builder.HasKey(p => p.Id);

            // 2. Property Configurations

            builder.HasQueryFilter(p => !p.IsDeleted); // Soft Delete Filter

            builder.Property(p => p.Title)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(p => p.Description)
                   .IsRequired()
                   .HasMaxLength(700);

            builder.Property(p => p.CreatedAt)
                   .IsRequired()
                   .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(p => p.UpdatedAt)
                 .IsRequired(false);

            builder.Property(p => p.DeletedAt)
                   .IsRequired(false);

            builder.Property(p => p.IsDeleted)
                  .HasDefaultValue(false);

            builder.Property(o => o.IsActive)
                   .IsRequired()
                   .HasDefaultValue(true);


            // Relationships
            builder.HasOne(p => p.AppUser)
                   .WithMany(u => u.Posts)
                   .HasForeignKey(p => p.AppUserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.SportType)
                   .WithMany()
                   .HasForeignKey(o => o.SportTypeId)
                   .OnDelete(DeleteBehavior.Restrict);

            // 4. Strategic Indexing (Performance Tuning)
            builder.HasIndex(p => p.Title)
                   .HasDatabaseName("IX_Post_Title_Search");

            builder.HasIndex(p => p.CreatedAt)
                   .HasDatabaseName("IX_Post_CreatedAt_Sort");

            builder.HasIndex(p => new { p.IsActive })
                   .HasDatabaseName("IX_Post_Feed_Filter");

            // 5. Database Level Check Constraints (Data Integrity)
            builder.ToTable(t =>
            {
                // Ensure Title is not just whitespace (Min length of 1 actual character)
                t.HasCheckConstraint("CK_Post_Title_NotEmpty", "LEN(TRIM([Title])) > 0");

                // Ensure SportTypeId is a valid positive ID
                t.HasCheckConstraint("CK_Post_SportTypeId_Positive", "[SportTypeId] > 0");
            });
        }
    }
}

