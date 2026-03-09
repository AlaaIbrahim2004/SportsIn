namespace SportsInDAL.Data.Entities.Payments
{
    public class SubscriptionPlan
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!; // Free, Premium, Gold
        public decimal Price { get; set; }
        public string? Description { get; set; }

        public int MonthlyAdLimit { get; set; }
        public int MonthlyVideoAnalysisLimit { get; set; } // -1 unlimited
        public bool HasDetailedReports { get; set; } // additional in Premium/Gold
        public int DurationDays { get; set; } = 30;
    }
}
