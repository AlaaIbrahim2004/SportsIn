using Microsoft.AspNetCore.Identity;
using SportsInDAL.Data.Entities.Enums;

namespace SportsInDAL.Data.Entities
{
    public class AppUser:IdentityUser
    {
        public Gender Gender { get; set; }
        public string Location { get; set; } = null!;
        public virtual Player? PlayerProfile { get; set; }
        public virtual Coach? CoachProfile { get; set; }
        public virtual Club? ClubProfile { get; set; }
        public virtual Scout? ScoutProfile { get; set; }
        public virtual Institute? InstituteProfile { get; set; }

    }
}
