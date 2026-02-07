using Microsoft.AspNetCore.Identity;
using SportsInDAL.Data.Entities.Enums;

namespace SportsInDAL.Data.Entities
{
    public class AppUser : IdentityUser
    {
        public Name Name { get; set; } = null!;
        public Gender Gender { get; set; }
        public string Location { get; set; } = null!;
        public virtual Player? PlayerProfile { get; set; }
        public virtual Coach? CoachProfile { get; set; }
        public virtual Club? ClubProfile { get; set; }
        public virtual Scout? ScoutProfile { get; set; }
        public virtual Institute? InstituteProfile { get; set; }
        public string? ProfilePicture { get; set; }
        public bool IsAgree { get; set; }
        public string? Bio { get; set; }

        // --- ★★★ الإضافات الجديدة ---
        public string? PasswordResetCode { get; set; }
        public DateTime? ResetCodeExpiry { get; set; }

        // Posts
        public virtual ICollection<Post> Posts { get; set; } = new HashSet<Post>();

    }
}
