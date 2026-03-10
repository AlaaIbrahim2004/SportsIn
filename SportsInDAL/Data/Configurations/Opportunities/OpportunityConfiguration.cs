using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities.Opportunities;

namespace SportsInDAL.Data.Configurations.Opportunities
{
    /// <summary>
    /// Database configuration for the Opportunity entity using Fluent API.
    /// Includes strategic indexing and check constraints for data integrity.
    /// </summary>
    public class OpportunityConfiguration : IEntityTypeConfiguration<Opportunity>
    {
        public void Configure(EntityTypeBuilder<Opportunity> builder)
        {
            // 1. Primary Key
            builder.HasKey(o => o.Id);

            // 2. Property Configurations
            builder.Property(o => o.Title)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(o => o.Description)
                   .IsRequired();

            builder.Property(o => o.Location)
                   .HasMaxLength(250);

            builder.Property(o => o.CreatedAt)
                   .IsRequired()
                   .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(o => o.EndDate)
                   .IsRequired();

            builder.Property(o => o.IsActive)
                   .IsRequired()
                   .HasDefaultValue(true);

            builder.Property(o=>o.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            // 3. Relationships
            builder.HasOne(o => o.Publisher)
                   .WithMany()
                   .HasForeignKey(o => o.PublisherId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(o => o.SportType)
                   .WithMany()
                   .HasForeignKey(o => o.SportTypeId)
                   .OnDelete(DeleteBehavior.Restrict);

            // 4. Strategic Indexing (Performance Tuning)
            builder.HasIndex(o => o.Title)
                   .HasDatabaseName("IX_Opportunity_Title_Search");

            builder.HasIndex(o => o.CreatedAt)
                   .HasDatabaseName("IX_Opportunity_CreatedAt_Sort");

            builder.HasIndex(o => new { o.IsActive, o.EndDate })
                   .HasDatabaseName("IX_Opportunity_Feed_Filter");

            builder.HasQueryFilter(o => !o.IsDeleted);

            // 5. Database Level Check Constraints (Data Integrity)
            builder.ToTable(t =>
            {
                // Ensure EndDate is strictly after CreatedAt
                t.HasCheckConstraint("CK_Opportunity_EndDate_After_CreatedAt", "[EndDate] > [CreatedAt]");

                // Ensure Title is not just whitespace (Min length of 1 actual character)
                t.HasCheckConstraint("CK_Opportunity_Title_NotEmpty", "LEN(TRIM([Title])) > 0");

                // Ensure SportTypeId is a valid positive ID
                t.HasCheckConstraint("CK_Opportunity_SportTypeId_Positive", "[SportTypeId] > 0");
            });
        }
    }
}