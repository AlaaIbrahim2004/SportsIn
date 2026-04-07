namespace SportsInDAL.Data.Entities.Advertisements
{
    public class Advertisement : BaseEntity
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string? MediaUrl { get; set; }
        public decimal Price { get; set; }
        public string? ActionUrl { get; set; }
        public string? ActionText { get; set; }
        public bool IsPaid { get; set; } = false;
        public bool IsActive { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int ViewCount { get; set; }
        public int ClickCount { get; set; }

        public int SportTypeId { get; set; }
        public virtual SportTypeEntity SportType { get; set; } = null!;


        public double VideoDuration { get; set; }

        public virtual ICollection<UserAdProgress> UserProgress { get; set; } = new HashSet<UserAdProgress>();


        public virtual ICollection<AdTargetAudience> TargetAudiences { get; set; } = new HashSet<AdTargetAudience>();

        public virtual ICollection<AdLike> Likes { get; set; } = new HashSet<AdLike>();
        public virtual ICollection<AdComment> Comments { get; set; } = new HashSet<AdComment>();
    }
}
