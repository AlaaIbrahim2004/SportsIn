using SportsInDAL.Data.Entities.Enums;

namespace SportsInBLL.Interfaces
{
    public interface IRecommendationService
    {
        Task<List<string>> GetRecommendationsAsync(string userId, string category, int count = 10, int offset = 0);
        Task<List<string>> GetLatestAsync(string category, int count = 10);
        Task<List<string>> GetPopularAsync(string category, int count = 10, int offset = 0);


        Task SyncUserAsync(string userId, string? gorseLabels);
        Task SyncItemAsync(string itemId, List<string> categories, List<string> labels, bool isHidden = false);
        Task SendFeedbackAsync(string feedbackType, string userId, string itemId, ActivityEntity entityType, ActivityAction actionType);
        Task DeleteFeedbackAsync(string feedbackType, string userId, string itemId, ActivityEntity entityType);

        Task<List<string>> GetItemNeighborsAsync(string itemId, string category, int count = 100);

    }
}
