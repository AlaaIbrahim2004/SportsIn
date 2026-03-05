using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.DTOs.Chat_DTOs
{
    public class ChatSearchDto
    {
        public string Id { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string? ImageUrl { get; set; }
        public string Type { get; set; } = null!; // "User" or "Group"
        public bool IsOnline { get; set; }
    }
}
