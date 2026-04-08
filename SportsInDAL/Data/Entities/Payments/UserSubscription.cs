namespace SportsInDAL.Data.Entities.Payments
{
    public class UserSubscription : BaseEntity
    {
        public Guid SubscriptionPlanId { get; set; }
        public virtual SubscriptionPlan SubscriptionPlan { get; set; } = null!;

        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; } = true;
        public int AdsUsedThisMonth { get; set; } = 0;
        public int VideoAnalysisUsedThisMonth { get; set; } = 0;
    }
}
