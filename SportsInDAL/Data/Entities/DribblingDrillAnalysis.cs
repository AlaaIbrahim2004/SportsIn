using System.ComponentModel.DataAnnotations.Schema;

namespace SportsInDAL.Data.Entities
{
    public class DribblingDrillAnalysis
    {
        public int Id { get; set; }

        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public AppUser User { get; set; }

        public string OriginalVideoUrl { get; set; }
        public string AnalyzedVideoUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public double DrillDurationSeconds { get; set; }
        public int TotalTouches { get; set; }
        public double TouchesPerSecond { get; set; }
        public double AvgPlayerSpeedKmh { get; set; }
        public double AvgBallDistanceMeters { get; set; }
        public double HeadUpPercentage { get; set; }
        public double HipBounceVarianceMeters { get; set; }
        public int ConePassesForward { get; set; }
        public int ConePassesBackward { get; set; }
        public int ConeHits { get; set; }
    }
}
