namespace SportsInBLL.DTOs.Payments
{
    public class SubscriptionPlanResponseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public int MonthlyAdLimit { get; set; }
        public int MonthlyVideoAnalysisLimit { get; set; }
        public bool HasDetailedReports { get; set; }
        public int DurationDays { get; set; }

    }
}
