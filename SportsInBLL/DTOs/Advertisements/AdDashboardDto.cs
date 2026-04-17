namespace SportsInBLL.DTOs.Advertisements
{
    public class AdDashboardDto
    {
        public int TotalAds { get; set; }
        public int TotalViews { get; set; }
        public int TotalClicks { get; set; }
        public double AverageCompletionRate { get; set; }
        public double TotalEngagementSeconds { get; set; }
    }
}
