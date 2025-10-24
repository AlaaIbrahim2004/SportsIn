using SportsInDAL.Data.Entities.Enums;

namespace SportsInDAL.Data.Entities
{ 
    public class Scout:AppUser
    {
        public SportType SportType { get; set; }
        public int Experience_Years { get; set; }
        public int NumberOfPlayer { get; set; }

    }
}
