using SportsInDAL.Data.Entities.Enums;

namespace SportsInDAL.Data.Entities
{
    public class Club:AppUser
    {
      
        public DateOnly Foundation_Date { get; set; }
        public SportType[] SportType { get; set; } = null!;
        // public int Members { get; set; }

        // 1-to-Many: A Club can have many Players
        // public ICollection<Player> Players { get; set; } = new List<Player>();

        // 1-to-Many: A Club can post many Opportunities
        //public ICollection<Opportunity> Opportunities { get; set; } = new List<Opportunity>();
    }
}
