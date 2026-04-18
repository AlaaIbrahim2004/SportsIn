using SportsInDAL.Data.Entities.Enums;

namespace SportsInDAL.Data.Entities
{
    public class Player
    {
        public int PlayerId { get; set; }
        public bool Club { get; set; }
        public string? Position { get; set; }
        public double Height { get; set; }
        public double Weight { get; set; }
        public SportType SportType { get; set; }
        public int Age { get; set; }
        public AppUser ApplicationUser { get; set; } = null!;
        public string AppUserId { get; set; } = null!;

        public string ? CurrentClubName { get; set; }
        #region Recommendation
        public string? GorseLabels { get; set; }
        #endregion
    }
}
