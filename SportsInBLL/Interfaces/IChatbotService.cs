using SportsInBLL.DTOs.Chatbot;

namespace SportsInBLL.Interfaces
{
    public interface IChatbotService
    {
        public Task<AiChatResponse> AskQuestionAsync(string userId, string sessionId, string question);
        Task<IEnumerable<SessionResponseDto>> GetUserSessionsAsync(string userId);
        Task<IEnumerable<MessageResponseDto>> GetSessionMessagesAsync(string userId, string sessionId);
        Task<bool> DeleteSessionAsync(string userId, string sessionId);
        Task<bool> RenameSessionAsync(string userId, string sessionId, string newName);
    }
}
