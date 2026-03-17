using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInDAL.Data.Configurations.Notifications
{
    public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            // Primary Key (If handled by BaseEntity configuration, this might be redundant but safe to keep)
            builder.HasKey(n => n.Id);

            // Property Configurations
            builder.Property(n => n.Title)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(n => n.Body)
                   .IsRequired()
                   .HasMaxLength(500);

            builder.Property(n => n.AppUserId)
                   .IsRequired();

            // Relationships

            // 1. Receiver Relationship (Cascade delete if the receiver is deleted)
            builder.HasOne(n => n.AppUser)
                   .WithMany()
                   .HasForeignKey(n => n.AppUserId)
                   .OnDelete(DeleteBehavior.Cascade);

            // 2. Sender Relationship (Restrict delete to prevent destroying the receiver's notification history)
            builder.HasOne(n => n.Sender)
                   .WithMany()
                   .HasForeignKey(n => n.SenderId)
                   .IsRequired(false) // Sender is optional (for System Alerts)
                   .OnDelete(DeleteBehavior.Restrict);

            // Indexes for Performance
            // Extremely important for fetching the "Recent Notifications" feed efficiently
            builder.HasIndex(n => n.CreatedAt).HasDatabaseName("IX_Notification_CreatedAt_Sort");
            builder.HasIndex(n => new { n.AppUserId, n.IsRead }).HasDatabaseName("IX_Notification_UserReadStatus");
        }
    }
}
