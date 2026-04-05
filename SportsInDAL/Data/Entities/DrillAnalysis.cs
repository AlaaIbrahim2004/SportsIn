using System.ComponentModel.DataAnnotations.Schema;

namespace SportsInDAL.Data.Entities
{
    public class DrillAnalysis
    {
        public int Id { get; set; }

        public string OriginalVideoUrl { get; set; }
        public double KeeperHeightMeters { get; set; }

        public double ReactionTimeSec { get; set; }
        public double MaxExtensionMeters { get; set; }
        public double MaxVelocityKmh { get; set; }
        public double DeepestKneeAngleDeg { get; set; }

        public string AnalyzedVideoUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        #region Video Analysis
        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public AppUser User { get; set; }
        #endregion
    }
}
