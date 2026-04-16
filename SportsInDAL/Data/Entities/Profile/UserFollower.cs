using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInDAL.Data.Entities.Profile
{
    public class UserFollower
    {
        // The user who initiated the follow action
        public string ObserverId { get; set; } = null!;
        public virtual AppUser Observer { get; set; } = null!;

        // The user being followed
        public string TargetId { get; set; } = null!;
        public virtual AppUser Target { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
