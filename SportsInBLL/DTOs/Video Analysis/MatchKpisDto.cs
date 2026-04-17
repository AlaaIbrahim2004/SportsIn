using System.Text.Json.Serialization;

namespace SportsInBLL.DTOs.Video_Analysis
{
    public class MatchKpisDto
    {
        [JsonPropertyName("match_summary")]
        public MatchSummaryDto MatchSummary { get; set; }

        [JsonPropertyName("video_info")]
        public VideoInfoDto VideoInfo { get; set; }
    }

    public class MatchSummaryDto
    {
        [JsonPropertyName("possession_percentage")]
        public Dictionary<string, double> Possession { get; set; }

        [JsonPropertyName("team_performance")]
        public Dictionary<string, TeamStatsDto> TeamPerformance { get; set; }

        [JsonPropertyName("highlights")]
        public HighlightsDto Highlights { get; set; }
    }

    public class TeamStatsDto
    {
        [JsonPropertyName("distance_covered_km")]
        public double DistanceCoveredKm { get; set; }

        [JsonPropertyName("top_speed_kmh")]
        public double TopSpeedKmh { get; set; }
    }

    public class HighlightsDto
    {
        [JsonPropertyName("top_sprint_speed")]
        public double TopSprintSpeed { get; set; }
    }

    public class VideoInfoDto
    {
        [JsonPropertyName("total_frames")]
        public int TotalFrames { get; set; }
    }
}
