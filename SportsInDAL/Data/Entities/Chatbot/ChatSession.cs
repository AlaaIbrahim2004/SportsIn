using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SportsInDAL.Data.Entities.chatbot
{
    public class ChatSession
    {
        [Key]
        public string SessionId { get; set; }
        public string? SessionName { get; set; }

        // --- ربط اليوزر بالمحادثة ---
        [Required]
        public string UserId { get; set; } // الفورين كي نوعه string

        [ForeignKey("UserId")]
        public virtual AppUser User { get; set; }
        // -----------------------------

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // العلاقة بين المحادثة والرسائل بتاعتها
        public virtual ICollection<ChatMessage> Messages { get; set; } = new HashSet<ChatMessage>();
    }
}
