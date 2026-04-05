using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities.Posts;

namespace SportsInDAL.Data.Configurations.Posts
{
    public class PostLikeConfiguration : IEntityTypeConfiguration<PostLike>
    {
        public void Configure(EntityTypeBuilder<PostLike> builder)
        {
            builder.HasKey(l => l.Id);

            builder.HasQueryFilter(l => !l.IsDeleted);

            builder.Property(l => l.CreatedAt)
                   .IsRequired()
                   .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(p => p.UpdatedAt)
                   .IsRequired(false);

            builder.Property(p => p.DeletedAt)
                   .IsRequired(false);

            builder.Property(p => p.IsDeleted)
                  .HasDefaultValue(false);

            // 4. Relationships
            builder.HasOne(l => l.Post)
                   .WithMany(p => p.Likes)
                   .HasForeignKey(l => l.PostId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(l => l.AppUser)
                   .WithMany()
                   .HasForeignKey(l => l.AppUserId)
                   .OnDelete(DeleteBehavior.Restrict);

            // 5. Strategic Indexing (Unique Like)
            builder.HasIndex(l => new { l.PostId, l.AppUserId })
                   .IsUnique()
                   .HasDatabaseName("UX_Post_User_Like");
        }
    }
}
