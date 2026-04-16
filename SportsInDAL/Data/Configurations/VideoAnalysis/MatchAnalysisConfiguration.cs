using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities.VideoAnalysis;

namespace SportsInDAL.Data.Configurations.VideoAnalysis
{
    public class MatchAnalysisConfiguration : IEntityTypeConfiguration<MatchAnalysis>
    {
        public void Configure(EntityTypeBuilder<MatchAnalysis> builder)
        {
            builder.HasKey(a => a.Id);
            builder.HasQueryFilter(a => !a.IsDeleted);

            builder.HasOne(a => a.User)
                   .WithMany(u => u.MatchAnalyses)
                   .HasForeignKey(a => a.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.CreatedByUser)
                   .WithMany()
                   .HasForeignKey(a => a.CreatedByUserId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}