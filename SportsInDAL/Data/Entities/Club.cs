using SportsInDAL.Data.Entities.Enums;

namespace SportsInDAL.Data.Entities
{
    public class Club
    {
        public int ClubId { get; set; }
        public DateOnly Foundation_Date { get; set; }
        public SportType[] SportType { get; set; } = null!;
        public AppUser ApplicationUser { get; set; } = null!;
        public string AppUserId { get; set; } = null!;
        public virtual ICollection<ClubSportType> ClubSportTypes { get; set; } = new HashSet<ClubSportType>();
    }
}
