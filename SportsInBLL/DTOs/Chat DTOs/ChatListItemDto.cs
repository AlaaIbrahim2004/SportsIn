using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.DTOs.Chat_DTOs
{
    /// <summary>
    /// DTO for displaying a conversation summary in the message list (Screen 1).
    /// </summary>
    public class ChatListItemDto
    {
        public string TargetId { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? ImageUrl { get; set; }
        public string LastMessage { get; set; } = null!;
        public DateTime LastMessageTime { get; set; }
        public int UnreadCount { get; set; }
        public bool IsGroup { get; set; }
        public bool IsOnline { get; set; } // For the green dot indicator
        public int LastMessageStatus { get; set; } // 1=Sent, 2=Delivered, 3=Seen
    }
}
