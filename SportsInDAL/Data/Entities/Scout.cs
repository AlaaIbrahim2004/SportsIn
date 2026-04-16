using SportsInDAL.Data.Entities.Enums;

namespace SportsInDAL.Data.Entities
{
    public class Scout
    {
        public int ScoutId { get; set; }
        public SportType SportType { get; set; }
        public int Age { get; set; }
        public int Experience_Years { get; set; }
        public int NumberOfPlayer { get; set; }
        public AppUser ApplicationUser { get; set; } = null!;
        public string AppUserId { get; set; } = null!;
        #region Recommendation
        public string? GorseLabels { get; set; }
        #endregion
    }
}
