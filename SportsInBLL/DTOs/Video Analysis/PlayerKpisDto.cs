using System.Text.Json.Serialization;

namespace SportsInBLL.DTOs.Video_Analysis
{
    public class PlayerKpisDto
    {
        [JsonPropertyName("drill_duration_seconds")]
        public double DrillDurationSeconds { get; set; }

        [JsonPropertyName("total_ball_touches")]
        public int TotalBallTouches { get; set; }

        [JsonPropertyName("avg_ball_speed_kmh")]
        public double AvgBallSpeedKmh { get; set; }

        [JsonPropertyName("avg_player_speed_kmh")]
        public double AvgPlayerSpeedKmh { get; set; }

        [JsonPropertyName("avg_r_knee_angle_deg")]
        public double AvgRKneeAngleDeg { get; set; }
    }
}
