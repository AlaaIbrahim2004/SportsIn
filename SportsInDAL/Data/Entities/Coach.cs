using SportsInDAL.Data.Entities.Enums;

namespace SportsInDAL.Data.Entities
{
    public class Coach
    {
        public int CoachId { get; set; }
        public string? Club { get; set; }
        public string Specialist { get; set; } = null!;
        public int Experience_Years { get; set; }
        public List<string>? Certifications { get; set; }
        public SportType SportType { get; set; }
        public AppUser ApplicationUser { get; set; } = null!;
        public string AppUserId { get; set; } = null!;

       
    }
}
