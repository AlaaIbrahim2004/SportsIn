using System.ComponentModel.DataAnnotations.Schema;

namespace SportsInDAL.Data.Entities.VideoAnalysis
{
    public class MatchAnalysis
    {
        public Guid Id { get; set; }

        public string? UserId { get; set; }
        [ForeignKey("UserId")]
        public AppUser? User { get; set; }

        public string? CreatedByUserId { get; set; }
        [ForeignKey("CreatedByUserId")]
        public virtual AppUser? CreatedByUser { get; set; }

        public string? OriginalVideoUrl { get; set; }
        public string? AnalyzedVideoUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // KPI: Possession Percentage
        public double Team1Possession { get; set; }
        public double Team2Possession { get; set; }

        // KPI: Team 1 Performance
        public double Team1DistanceCoveredKm { get; set; }
        public double Team1TopSpeedKmh { get; set; }

        // KPI: Team 2 Performance
        public double Team2DistanceCoveredKm { get; set; }
        public double Team2TopSpeedKmh { get; set; }

        // KPI: Highlights
        public double TopSprintSpeed { get; set; }

        // KPI: Video Info (without processed_successfully)
        public int TotalFrames { get; set; }

        public bool IsPaid { get; set; } = false;

        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
    }
}