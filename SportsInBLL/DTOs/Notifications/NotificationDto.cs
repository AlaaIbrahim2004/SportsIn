using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.DTOs.Notifications
{
    public class NotificationDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string Body { get; set; } = null!;
        public string Type { get; set; } = null!; // Converted to string (e.g., "PostLike") for easier mobile handling
        public string? RelatedEntityId { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }

        // --- Sender Details (Crucial for the Avatar in UI) ---
        public string? SenderId { get; set; }
        public string? SenderName { get; set; }
        public string? SenderImage { get; set; }

        public bool RequiresAction { get; set; }
        public string? ActionStatus { get; set; } // "Pending", "Accepted", "Rejected", null
    }
}
