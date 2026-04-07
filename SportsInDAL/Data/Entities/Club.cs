namespace SportsInDAL.Data.Entities
{
    public class Club
    {
        public int ClubId { get; set; }
        public DateOnly Foundation_Date { get; set; }
        public AppUser ApplicationUser { get; set; } = null!;
        public string AppUserId { get; set; } = null!;
        public virtual ICollection<ClubSportType> ClubSportTypes { get; set; } = new HashSet<ClubSportType>();
        #region Recommendation
        public string? GorseLabels { get; set; }
        #endregion
    }
}
