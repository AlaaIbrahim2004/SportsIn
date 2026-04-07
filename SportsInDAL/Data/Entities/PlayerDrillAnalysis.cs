using System.ComponentModel.DataAnnotations.Schema;

namespace SportsInDAL.Data.Entities
{
    public class PlayerDrillAnalysis
    {
        public int Id { get; set; }

        public string OriginalVideoUrl { get; set; }

        public double DrillDurationSeconds { get; set; }
        public int TotalBallTouches { get; set; }
        public double AvgBallSpeedKmh { get; set; }
        public double AvgPlayerSpeedKmh { get; set; }
        public double AvgRKneeAngleDeg { get; set; }

        public string AnalyzedVideoUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        #region Video Analysis
        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public AppUser User { get; set; }
        #endregion
    }
}
