using System.Text.Json.Serialization;

namespace SportsInBLL.DTOs.Video_Analysis
{
    public class PlayerApiResponseDto
    {
        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("kpis")]
        public PlayerKpisDto Kpis { get; set; }

        [JsonPropertyName("analyzed_video_url")]
        public string AnalyzedVideoUrl { get; set; }
    }
}
