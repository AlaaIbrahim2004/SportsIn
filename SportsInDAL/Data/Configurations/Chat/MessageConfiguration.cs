using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities.Chat;

namespace SportsInDAL.Data.Configurations.Chat
{
    public class MessageConfiguration : IEntityTypeConfiguration<Message>
    {
        public void Configure(EntityTypeBuilder<Message> builder)
        {
            builder.HasKey(m => m.Id);
            builder.Property(m => m.Content).IsRequired().HasMaxLength(2000);

            // Configure relation for the Sender
            builder.HasOne(m => m.Sender)
                   .WithMany() // User can send many messages
                   .HasForeignKey(m => m.SenderId)
                   .OnDelete(DeleteBehavior.Restrict); // Prevent multiple cascade paths

            // Configure relation for the Receiver (Private Chat)
            builder.HasOne(m => m.Receiver)
                   .WithMany() // User can receive many messages
                   .HasForeignKey(m => m.ReceiverId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Configure relation for the Group (Group Chat)
            builder.HasOne(m => m.Group)
                   .WithMany(g => g.Messages)
                   .HasForeignKey(m => m.GroupId)
                   .OnDelete(DeleteBehavior.Cascade); // Delete messages if group is deleted
        }
    }
}