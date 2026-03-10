using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities.Advertisements;

namespace SportsInDAL.Data.Configurations.Advertisements
{
    public class AdvertisementConfiguration : IEntityTypeConfiguration<Advertisement>
    {
        public void Configure(EntityTypeBuilder<Advertisement> builder)
        {
            builder.HasKey(a => a.Id);
            builder.HasQueryFilter(a => !a.IsDeleted);

            builder.Property(a => a.Title).IsRequired().HasMaxLength(200);
            builder.Property(a => a.Description).IsRequired().HasMaxLength(1500);
            builder.Property(a => a.Price).HasColumnType("decimal(18,2)");
            builder.Property(a => a.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            // Relationships
            builder.HasOne(a => a.AppUser)
                   .WithMany(u => u.Advertisements)
                   .HasForeignKey(a => a.AppUserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.SportType)
                   .WithMany()
                   .HasForeignKey(a => a.SportTypeId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Strategic Indexing
            builder.HasIndex(a => a.Title).HasDatabaseName("IX_Ad_Title_Search");
            builder.HasIndex(a => a.IsActive).HasDatabaseName("IX_Ad_Active_Status");
            builder.HasIndex(a => a.SportTypeId).HasDatabaseName("IX_Ad_SportType_Search");

            // Database Constraints
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Ad_Price_NonNegative", "[Price] >= 0");
                t.HasCheckConstraint("CK_Ad_Dates_Valid", "[EndDate] >= [StartDate]");
            });
        }
    }
}
