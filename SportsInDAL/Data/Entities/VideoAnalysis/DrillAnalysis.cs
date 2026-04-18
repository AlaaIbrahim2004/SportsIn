using System.ComponentModel.DataAnnotations.Schema;

namespace SportsInDAL.Data.Entities.VideoAnalysis
{
    public class DrillAnalysis
    {
        public Guid Id { get; set; }

        public string? OriginalVideoUrl { get; set; }
        public double KeeperHeightMeters { get; set; }

        public double ReactionTimeSec { get; set; }
        public double MaxExtensionMeters { get; set; }
        public double MaxVelocityKmh { get; set; }
        public double DeepestKneeAngleDeg { get; set; }

        public string? AnalyzedVideoUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        #region Video Analysis
        public string? UserId { get; set; }

        [ForeignKey("UserId")]
        public AppUser? User { get; set; }

        public string? CreatedByUserId { get; set; }
        [ForeignKey("CreatedByUserId")]
        public virtual AppUser? CreatedByUser { get; set; }
        #endregion

        public bool IsPaid { get; set; } = false;

        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }

    }
}
