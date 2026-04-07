using SportsInBLL.DTOs;
using SportsInBLL.DTOs.Achievements;
using SportsInBLL.DTOs.Shared;

namespace SportsInBLL.Interfaces
{
    public interface IAchievementService
    {
        Task<PagedResultDto<AchievementResponseDto>> GetAchievementsAsync(string userId, string? searchTerm, string? currentUserId, int pageNumber = 1, int pageSize = 10);
        Task<AchievementResponseDto> GetAchievementByIdAsync(Guid id, string? currentUserId);
        Task<AuthResponseDto> CreateAchievementAsync(AchievementDetailsFormDto dto, string currentUserId);
        Task<AuthResponseDto> UpdateAchievementAsync(Guid id, AchievementDetailsFormDto dto, string currentUserId);
        Task<AuthResponseDto> DeleteAchievementAsync(Guid id, string currentUserId);
    }
}
