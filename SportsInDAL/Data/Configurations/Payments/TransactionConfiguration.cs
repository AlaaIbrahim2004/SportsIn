using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities.Payments;

namespace SportsInDAL.Data.Configurations.Payments
{
    public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.HasKey(t => t.Id);

            builder.HasQueryFilter(t => !t.IsDeleted);

            builder.Property(t => t.Amount).HasColumnType("decimal(18,2)");
            builder.Property(t => t.GatewayTransactionId).HasMaxLength(100);
            builder.Property(t => t.GatewayReferenceCode).HasMaxLength(50); // For Fawry
            builder.Property(t => t.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            // Relationships
            builder.HasOne(t => t.AppUser)
                   .WithMany()
                   .HasForeignKey(t => t.AppUserId)
                   .OnDelete(DeleteBehavior.NoAction);

            // Critical Indexes for Financial Queries
            builder.HasIndex(t => t.GatewayTransactionId).HasDatabaseName("IX_Transaction_GatewayId");
            builder.HasIndex(t => t.Status).HasDatabaseName("IX_Transaction_Status");
            builder.HasIndex(t => new { t.TargetType, t.TargetId }).HasDatabaseName("IX_Transaction_Target_Lookup");
            builder.HasIndex(t => t.CreatedAt).HasDatabaseName("IX_Transaction_Date_Sort");

            builder.ToTable(table =>
            {
                table.HasCheckConstraint("CK_Transaction_Amount_Positive", "[Amount] >= 0");
            });
        }
    }
}
