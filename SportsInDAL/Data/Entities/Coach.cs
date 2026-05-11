using SportsInDAL.Data.Entities.Enums;

namespace SportsInDAL.Data.Entities
{
    public class Coach
    {
        public int CoachId { get; set; }
        public bool Club { get; set; }
        public int Age { get; set; }

        public string? Specialist { get; set; }
        public int Experience_Years { get; set; }
        public virtual ICollection<CoachCertification> CoachCertifications { get; set; } = new HashSet<CoachCertification>();
        public SportType SportType { get; set; }
        public AppUser ApplicationUser { get; set; } = null!;
        public string AppUserId { get; set; } = null!;
        #region Recommendation
        public string? GorseLabels { get; set; }
        public string? CurrentClubName { get; set; }
        #endregion

    }
}
