using SportsInDAL.Data.Entities.Enums;

namespace SportsInDAL.Data.Entities
{
    public class Institute
    {
        public int InstituteId { get; set; }
        public string? Industry { get; set; }
        public SportType SportType { get; set; }
        public AppUser ApplicationUser { get; set; } = null!;
        public string AppUserId { get; set; } = null!;
        #region Recommendation
        public string? GorseLabels { get; set; }
        #endregion
    }
}
