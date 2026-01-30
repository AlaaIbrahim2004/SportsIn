using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities;

namespace SportsInDAL.Data.Configurations
{
    public class ActivityLogConfiguration : IEntityTypeConfiguration<ActivityLog>
    {
        public void Configure(EntityTypeBuilder<ActivityLog> builder)
        {
            // 1. Primary Key
            builder.HasKey(a => a.Id);

            // 2. Property Configurations
            builder.Property(a => a.Timestamp)
                   .IsRequired()
                   .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(a => a.AdditionalInfo)
                   .HasMaxLength(500);

            // 3. Relationships
            builder.HasOne(a => a.AppUser)
                   .WithMany()
                   .HasForeignKey(a => a.AppUserId)
                   .OnDelete(DeleteBehavior.Cascade);

            // 4. Strategic Indexing 
            builder.HasIndex(a => a.AppUserId)
                   .HasDatabaseName("IX_Activity_User");

            builder.HasIndex(a => a.Timestamp)
                   .HasDatabaseName("IX_Activity_Timeline");

            builder.HasIndex(a => new { a.EntityType, a.EntityId })
                   .HasDatabaseName("IX_Activity_Target_Lookup");
        }
    }
}
