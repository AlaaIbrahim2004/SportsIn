using System.Text.Json.Serialization;

namespace SportsInBLL.DTOs.Video_Analysis
{
    public class DribblingApiResponseDto
    {
        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("kpis")]
        public DribblingKpisDto Kpis { get; set; }

        [JsonPropertyName("analyzed_video_url")]
        public string AnalyzedVideoUrl { get; set; }
    }
}
