namespace SportsInBLL.Interfaces
{
    public interface IChatbotService
    {
        public Task<string> AskQuestionAsync(string userId, string sessionId, string question);
    }
}
