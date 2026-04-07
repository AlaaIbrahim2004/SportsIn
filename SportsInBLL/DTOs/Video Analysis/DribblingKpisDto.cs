using System.Text.Json.Serialization;

namespace SportsInBLL.DTOs.Video_Analysis
{
    public class DribblingKpisDto
    {
        [JsonPropertyName("drill_duration_seconds")]
        public double DrillDurationSeconds { get; set; }

        [JsonPropertyName("total_touches")]
        public int TotalTouches { get; set; }

        [JsonPropertyName("touches_per_second")]
        public double TouchesPerSecond { get; set; }

        [JsonPropertyName("avg_player_speed_kmh")]
        public double AvgPlayerSpeedKmh { get; set; }

        [JsonPropertyName("avg_ball_distance_meters")]
        public double AvgBallDistanceMeters { get; set; }

        [JsonPropertyName("head_up_percentage")]
        public double HeadUpPercentage { get; set; }

        [JsonPropertyName("hip_bounce_variance_meters")]
        public double HipBounceVarianceMeters { get; set; }

        [JsonPropertyName("cone_passes_forward")]
        public int ConePassesForward { get; set; }

        [JsonPropertyName("cone_passes_backward")]
        public int ConePassesBackward { get; set; }

        [JsonPropertyName("cone_hits")]
        public int ConeHits { get; set; }
    }
}
