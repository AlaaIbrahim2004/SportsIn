namespace SportsInBLL.DTOs.Courses
{
    public class WeeklyRevenueDto
    {
        public string WeekLabel { get; set; } = null!; // e.g., "Week 1"
        public decimal Revenue { get; set; }
    }
}
