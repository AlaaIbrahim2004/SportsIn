using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities.Payments;

namespace SportsInDAL.Data.Configurations.Payments
{
    public class SubscriptionPlanConfiguration : IEntityTypeConfiguration<SubscriptionPlan>
    {
        public void Configure(EntityTypeBuilder<SubscriptionPlan> builder)
        {
            builder.HasKey(sp => sp.Id);

            builder.Property(sp => sp.Name).IsRequired().HasMaxLength(50);
            builder.Property(sp => sp.Price).HasColumnType("decimal(18,2)");
            builder.Property(p => p.Description).HasMaxLength(1500);

            // Seeding Initial Plans based on UI
            builder.HasData(
                new SubscriptionPlan
                {
                    Id = Guid.Parse("A1B2C3D4-E5F6-4789-A1B2-C3D4E5F67890"), // Fixed Guid
                    Name = "Free",
                    Price = 0,
                    MonthlyAdLimit = 0,
                    MonthlyVideoAnalysisLimit = 3,
                    HasDetailedReports = false,
                    DurationDays = 30
                },
                new SubscriptionPlan
                {
                    Id = Guid.Parse("B2C3D4E5-F6A7-4890-B2C3-D4E5F6A78901"),
                    Name = "Premium",
                    Price = 200,
                    MonthlyAdLimit = 2,
                    MonthlyVideoAnalysisLimit = 6,
                    HasDetailedReports = true,
                    DurationDays = 30
                },
                new SubscriptionPlan
                {
                    Id = Guid.Parse("C3D4E5F6-A7B8-4901-C3D4-E5F6A7B89012"),
                    Name = "Gold",
                    Price = 500,
                    MonthlyAdLimit = 6,
                    MonthlyVideoAnalysisLimit = -1,
                    HasDetailedReports = true,
                    DurationDays = 30
                }
            );

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_SubscriptionPlan_Price_NonNegative", "[Price] >= 0");
            });
        }
    }
}
