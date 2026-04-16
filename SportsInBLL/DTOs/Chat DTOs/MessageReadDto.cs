using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.DTOs.Chat_DTOs
{
    public class MessageReadDto
    {
        public Guid Id { get; set; }
        public string Content { get; set; } = null!;
        public string? AttachmentUrl { get; set; }
        public DateTime SentAt { get; set; }
        public string SenderId { get; set; } = null!;
        public string SenderName { get; set; } = null!;
        public bool IsMe { get; set; }
        public bool IsEdited { get; set; }
        public int Status { get; set; } // 1: Sent, 2: Delivered, 3: Seen
    }
}
