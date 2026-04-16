namespace SportsInBLL.DTOs.Payments
{
    public class UserCurrentSubscriptionDetailsDto
    {
        // UserSubscription
        public string PlanName { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }

        // SubscriptionPlan
        public Guid PlanId { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public int MonthlyAdLimit { get; set; }
        public int MonthlyVideoAnalysisLimit { get; set; }
        public bool HasDetailedReports { get; set; }
        public int DurationDays { get; set; }
    }
}
