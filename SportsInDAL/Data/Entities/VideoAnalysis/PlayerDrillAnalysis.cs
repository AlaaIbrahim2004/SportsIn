using System.ComponentModel.DataAnnotations.Schema;

namespace SportsInDAL.Data.Entities.VideoAnalysis
{
    public class PlayerDrillAnalysis
    {
        public Guid Id { get; set; }

        public string? OriginalVideoUrl { get; set; }

        public double DrillDurationSeconds { get; set; }
        public int TotalBallTouches { get; set; }
        public double AvgBallSpeedKmh { get; set; }
        public double AvgPlayerSpeedKmh { get; set; }
        public double AvgRKneeAngleDeg { get; set; }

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
