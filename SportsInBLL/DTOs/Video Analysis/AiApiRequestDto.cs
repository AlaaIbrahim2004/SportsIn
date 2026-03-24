namespace SportsInBLL.DTOs.Video_Analysis
{
    public class AiApiRequestDto
    {
        //[JsonPropertyName("video_url")]
        public string video_url { get; set; }

        //[JsonPropertyName("keeper_height_m")]
        public double keeper_height_m { get; set; }
    }
}
