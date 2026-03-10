using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities.Posts;

namespace SportsInDAL.Data.Configurations.Posts
{
    public class PostCommentConfiguration : IEntityTypeConfiguration<PostComment>
    {
        public void Configure(EntityTypeBuilder<PostComment> builder)
        {
            // 1. Primary Key
            builder.HasKey(c => c.Id);

            // 2. Global Query Filter (Soft Delete)
            builder.HasQueryFilter(c => !c.IsDeleted);

            // 3. Property Configurations
            builder.Property(c => c.Text)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(c => c.CreatedAt)
                   .IsRequired()
                   .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(p => p.UpdatedAt)
                   .IsRequired(false);

            builder.Property(p => p.DeletedAt)
                   .IsRequired(false);

            builder.Property(p => p.IsDeleted)
                   .HasDefaultValue(false);

            // 4. Relationships
            builder.HasOne(c => c.Post)
                   .WithMany(p => p.Comments)
                   .HasForeignKey(c => c.PostId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(c => c.AppUser)
                   .WithMany()
                   .HasForeignKey(c => c.AppUserId)
                   .OnDelete(DeleteBehavior.Restrict);

            // 5. Strategic Indexing
            builder.HasIndex(c => c.PostId)
                   .HasDatabaseName("IX_Comment_PostId_Lookup");

            builder.HasIndex(c => c.CreatedAt)
                   .HasDatabaseName("IX_Comment_Latest");
        }
    }
}
