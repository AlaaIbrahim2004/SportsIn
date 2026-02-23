using System;
using System.Collections.Generic;

namespace SportsInDAL.Data.Entities.Chat
{
    /// <summary>
    /// Represents a messaging group (Chat Group).
    /// </summary>
    public class ChatGroup
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = null!; // Search will be performed on this field
        public string? Description { get; set; }
        public string? GroupPhotoUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // The user who created the group
        public string AdminId { get; set; } = null!;

        // Group visibility settings: Public, Friends, Team
        public string Visibility { get; set; } = "Public";

        // Navigation properties
        public virtual ICollection<ChatGroupMember> Members { get; set; } = new List<ChatGroupMember>();
        public virtual ICollection<Message> Messages { get; set; } = new List<Message>();
    }
}