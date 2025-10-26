using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities;

namespace SportsInDAL.Data.Configurations
{
    public class CoachCertificationConfiguration : IEntityTypeConfiguration<CoachCertification>
    {
        public void Configure(EntityTypeBuilder<CoachCertification> builder)
        {
            
            builder.HasKey(cc => new { cc.CoachId, cc.CertificationId });

            
            builder.HasOne(cc => cc.Coach)
                   .WithMany(c => c.CoachCertifications) 
                   .HasForeignKey(cc => cc.CoachId);

            builder.HasOne(cc => cc.Certification)
                   .WithMany(c => c.CoachCertifications)
                   .HasForeignKey(cc => cc.CertificationId);
        }
    }
}