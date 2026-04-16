using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities.Chat;

namespace SportsInDAL.Data.Configurations.Chat
{
    public class ChatGroupMemberConfiguration : IEntityTypeConfiguration<ChatGroupMember>
    {
        public void Configure(EntityTypeBuilder<ChatGroupMember> builder)
        {
            // Composite Primary Key (User cannot join the same group twice)
            builder.HasKey(gm => new { gm.GroupId, gm.UserId });

            builder.HasOne(gm => gm.Group)
                   .WithMany(g => g.Members)
                   .HasForeignKey(gm => gm.GroupId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(gm => gm.User)
                   .WithMany() // User can belong to many groups
                   .HasForeignKey(gm => gm.UserId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}