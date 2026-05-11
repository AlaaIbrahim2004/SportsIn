using SportsInDAL.Data.Entities.Enums.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInDAL.Data.Entities.Notifications
{
    public class Notification : BaseEntity
    {
        // 2. The Actor/Sender (Who did the action? e.g., Who liked the post?)
        // Nullable because System notifications don't have a specific user sender.
        public string? SenderId { get; set; }
        public virtual AppUser? Sender { get; set; }

        // 3. Notification Content
        public string Title { get; set; } = null!; // e.g., "Ahmed liked your post"
        public string Body { get; set; } = null!;  // e.g., "Morning run results..."

        // 4. Categorization
        public NotificationType Type { get; set; }

        // 5. Deep Linking (Entity ID)
        // Stores the ID of the Post, Opportunity, or Group so the mobile app knows what to open.
        public string? RelatedEntityId { get; set; }

        // 6. State
        public bool IsRead { get; set; } = false;

        public bool RequiresAction { get; set; } = false;

        public string? ActionStatus { get; set; }
    }
}
