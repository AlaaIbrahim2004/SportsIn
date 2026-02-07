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
    public class UserFollowerConfiguration : IEntityTypeConfiguration<UserFollower>
    {
        public void Configure(EntityTypeBuilder<UserFollower> builder)
        {
            // 1. Define Composite Primary Key (Observer + Target)
            builder.HasKey(f => new { f.ObserverId, f.TargetId });

            // 2. Configure Relations
            builder.HasOne(f => f.Observer)
                   .WithMany()
                   .HasForeignKey(f => f.ObserverId)
                   .OnDelete(DeleteBehavior.Restrict); // Important: Prevents SQL Server Multiple Cascade Paths error

            builder.HasOne(f => f.Target)
                   .WithMany()
                   .HasForeignKey(f => f.TargetId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
