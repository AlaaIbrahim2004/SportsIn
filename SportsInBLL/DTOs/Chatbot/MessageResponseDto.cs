namespace SportsInBLL.DTOs.Chatbot
{
    public class MessageResponseDto
    {
        public string Role { get; set; } // "user" or "bot"
        public string Content { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
