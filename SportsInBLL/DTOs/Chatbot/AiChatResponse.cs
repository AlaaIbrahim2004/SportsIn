namespace SportsInBLL.DTOs.Chatbot
{
    public class AiChatResponse
    {
        public string status { get; set; }
        public string session_id { get; set; }
        public string session_name { get; set; }
        public string answer { get; set; }
        public string message { get; set; }
    }
}
