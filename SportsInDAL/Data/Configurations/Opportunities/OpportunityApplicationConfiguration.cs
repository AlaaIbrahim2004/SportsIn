using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities.Opportunities;
namespace SportsInDAL.Data.Configurations.Opportunities
{
    /// <summary>
    /// Configuration for OpportunityApplication.
    /// Senior Note: We use a Surrogate Key (Id) instead of a Composite Key for easier 
    /// API management and better performance with EF Core tracking.
    /// </summary>
    public class OpportunityApplicationConfiguration : IEntityTypeConfiguration<OpportunityApplication>
    {
        public void Configure(EntityTypeBuilder<OpportunityApplication> builder)
        {
            builder.ToTable("OpportunityApplications");

            // 1. Primary Key
            builder.HasKey(ap => ap.Id);

            // 2. Unique Index (Composite Logic)
            builder.HasIndex(ap => new { ap.OpportunityId, ap.ApplicantId })
                   .IsUnique()
                   .HasDatabaseName("IX_Opportunity_Applicant_Unique");

            // 3. Status Constraints
            builder.Property(ap => ap.Status)
                   .IsRequired()
                       .HasMaxLength(20)
                       .HasDefaultValue("Pending");

            // 4. Default Date
            builder.Property(ap => ap.AppliedDate)
                   .HasDefaultValueSql("GETUTCDATE()");


            builder.Property(o => o.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            //   5.Relationships & Delete Behavior
            // Cascade Delete: If an Opportunity is deleted, its applications are useless.
            builder.HasOne(ap => ap.Opportunity)
                   .WithMany(o=>o.Applications)
                   .HasForeignKey(ap => ap.OpportunityId)
                   .OnDelete(DeleteBehavior.Cascade);

            // NoAction/Restrict: To avoid "Multiple Cascade Paths" error in SQL Server.
            // Also prevents losing club records if a user accidentally deletes their account.
            builder.HasOne(ap => ap.Applicant)
                               .WithMany()
                               .HasForeignKey(ap => ap.ApplicantId)
                               .OnDelete(DeleteBehavior.NoAction);

            builder.HasQueryFilter(o => !o.IsDeleted);
        }
    }
}