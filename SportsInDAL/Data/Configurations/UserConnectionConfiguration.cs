using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities.Profile;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInDAL.Data.Configurations
{
    public class UserConnectionConfiguration : IEntityTypeConfiguration<UserConnection>
    {
        public void Configure(EntityTypeBuilder<UserConnection> builder)
        {
            // 1. Define Composite Primary Key (Sender + Receiver)
            builder.HasKey(c => new { c.SenderId, c.ReceiverId });

            // 2. Configure Relations
            builder.HasOne(c => c.Sender)
                   .WithMany()
                   .HasForeignKey(c => c.SenderId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Receiver)
                   .WithMany()
                   .HasForeignKey(c => c.ReceiverId)
                   .OnDelete(DeleteBehavior.Restrict);

            // 3. Status limit
            builder.Property(c => c.Status).HasMaxLength(20);
        }
    }
}
