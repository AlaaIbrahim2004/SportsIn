using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities.VideoAnalysis;

namespace SportsInDAL.Data.Configurations.VideoAnalysis
{
    public class DribblingDrillAnalysisConfiguration : IEntityTypeConfiguration<DribblingDrillAnalysis>
    {
        public void Configure(EntityTypeBuilder<DribblingDrillAnalysis> builder)
        {
            builder.HasKey(d => d.Id);
            builder.HasQueryFilter(d => !d.IsDeleted);

            builder.HasOne(d => d.User)
                   .WithMany(u => u.DribblingDrillAnalyses)
                   .HasForeignKey(d => d.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(d => d.CreatedByUser)
                   .WithMany()
                   .HasForeignKey(d => d.CreatedByUserId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
