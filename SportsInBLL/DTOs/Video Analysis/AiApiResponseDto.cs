using System.Text.Json.Serialization;

namespace SportsInBLL.DTOs.Video_Analysis
{
    public class AiApiResponseDto
    {
        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("kpis")]
        public AiApiKpis Kpis { get; set; }

        [JsonPropertyName("analyzed_video_url")]
        public string AnalyzedVideoUrl { get; set; }
    }
}
