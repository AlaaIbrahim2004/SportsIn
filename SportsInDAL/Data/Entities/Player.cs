using SportsInDAL.Data.Entities.Enums;

namespace SportsInDAL.Data.Entities
{
    public class Player:AppUser
    {
        // This is a 1-to-1 relationship with ApplicationUser.
        // We make the ApplicationUserId the Primary Key.
        // public string ApplicationUserId { get; set; }
        //public ApplicationUser User { get; set; }
       // public int Id { get; set; }
        public string? Club { get; set; }
        public string ?Position { get; set; }
        public double Height { get; set; }
        public double Weight { get; set; }
        public SportType SportType { get; set; }
        public int Age { get; set; }

        // Many-to-1: A Player belongs to one Club (optional)
        // public int? ClubProfileId { get; set; }
        // public ClubProfile? ClubProfile { get; set; }

        // Many-to-Many: A Player can apply for many Opportunities
        //public ICollection<PlayerOpportunity> PlayerOpportunities { get; set; } = new List<PlayerOpportunity>();

        // 1-to-Many: A Player can have many Performance Analyses
        //public ICollection<PerformanceAnalysis> Analyses { get; set; } = new List<PerformanceAnalysis>();
    }
}
