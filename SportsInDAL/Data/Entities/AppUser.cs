using Microsoft.AspNetCore.Identity;
using SportsInDAL.Data.Entities.Enums;

namespace SportsInDAL.Data.Entities
{
    public class AppUser:IdentityUser
    {
        public Name Name { get; set; } = null!;
        public Gender Gender { get; set; }
        public string Location { get; set; } = null!;

    }
}
