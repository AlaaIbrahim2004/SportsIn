using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SportsInDAL.Data.Entities.chatbot
{
    public class ChatMessage
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string SessionId { get; set; }
        [ForeignKey("SessionId")]
        public virtual ChatSession ChatSession { get; set; }

        [Required]
        public string Sender { get; set; } // "User" or "AI"

        [Required]
        public string Content { get; set; }

        public DateTime SentAt { get; set; } = DateTime.UtcNow;
    }
}
