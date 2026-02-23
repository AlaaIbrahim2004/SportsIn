using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInDAL.Data.Entities.Chat
{
    /// <summary>
    /// Junction table representing the membership of a user in a Chat Group.
    /// </summary>
    public class ChatGroupMember
    {
        public Guid GroupId { get; set; }
        public virtual ChatGroup Group { get; set; } = null!;

        public string UserId { get; set; } = null!;
        public virtual AppUser User { get; set; } = null!;

        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

        // Can be used to grant moderator permissions
        public bool IsAdmin { get; set; } = false;
    }
}
