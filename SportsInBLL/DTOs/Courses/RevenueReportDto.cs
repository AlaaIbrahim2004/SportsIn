namespace SportsInBLL.DTOs.Courses
{
    public class RevenueReportDto
    {
        public decimal TotalAllTimeRevenue { get; set; }
        public decimal TotalMonthRevenue { get; set; }
        public List<WeeklyRevenueDto> WeeklyBreakdown { get; set; } = new();
        public int Month { get; set; }
        public int Year { get; set; }
    }
}
