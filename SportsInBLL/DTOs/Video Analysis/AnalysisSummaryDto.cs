namespace SportsInBLL.DTOs.Video_Analysis
{
    public class AnalysisSummaryDto
    {
        public string Id { get; set; }
        public string Type { get; set; } // "Goalkeeper", "Passing", "Dribbling", "Match"
        public DateTime CreatedAt { get; set; }
        public string OriginalVideoUrl { get; set; }
        public string AnalyzedVideoUrl { get; set; }
        public bool IsPaid { get; set; }

        public object? Player { get; set; }
        public object? Analyst { get; set; }
    }
}
