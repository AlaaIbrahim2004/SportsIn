using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities.Payments;

namespace SportsInDAL.Data.Configurations.Payments
{
    public class UserSubscriptionConfiguration : IEntityTypeConfiguration<UserSubscription>
    {
        public void Configure(EntityTypeBuilder<UserSubscription> builder)
        {
            builder.HasKey(us => us.Id);

            builder.HasQueryFilter(us => !us.IsDeleted); // Soft Delete

            builder.Property(us => us.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            // Relationships
            builder.HasOne(us => us.AppUser)
                   .WithMany() // User can have subscription history
                   .HasForeignKey(us => us.AppUserId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(us => us.SubscriptionPlan)
                   .WithMany()
                   .HasForeignKey(us => us.SubscriptionPlanId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Performance Indexes
            builder.HasIndex(us => us.AppUserId).HasDatabaseName("IX_UserSubscription_User");
            builder.HasIndex(us => new { us.AppUserId, us.IsActive }).HasDatabaseName("IX_User_ActiveSub_Lookup");
            builder.HasIndex(us => us.EndDate).HasDatabaseName("IX_Subscription_Expiry_Check");

            // Constraints
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_UserSubscription_Dates", "[EndDate] > [StartDate]");
            });
        }
    }
}
