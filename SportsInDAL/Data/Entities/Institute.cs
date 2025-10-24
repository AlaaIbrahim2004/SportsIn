using SportsInDAL.Data.Entities.Enums;

namespace SportsInDAL.Data.Entities
{
    public class Institute:AppUser
    {
         public string ?Industry { get; set; }
         public SportType SportType { get; set; }
       
    }
}
