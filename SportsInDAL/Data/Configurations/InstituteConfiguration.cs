using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities;

namespace SportsInDAL.Data.Configurations
{
    public class InstituteConfiguration : IEntityTypeConfiguration<Institute>
    {
        public void Configure(EntityTypeBuilder<Institute> builder)
        {
            builder.HasOne(c => c.ApplicationUser)
                   .WithOne(u => u.InstituteProfile)
                   .HasForeignKey<Institute>(c => c.AppUserId)
                   .IsRequired();

        }
    }
}