using System.Text.Json.Serialization;

namespace SportsInBLL.DTOs.Video_Analysis
{
    public class AiApiKpis
    {
        [JsonPropertyName("reaction_time_sec")]
        public double ReactionTimeSec { get; set; }

        [JsonPropertyName("max_extension_m")]
        public double MaxExtensionM { get; set; }

        [JsonPropertyName("max_velocity_kmh")]
        public double MaxVelocityKmh { get; set; }

        [JsonPropertyName("deepest_knee_angle_deg")]
        public double DeepestKneeAngleDeg { get; set; }
    }
}
