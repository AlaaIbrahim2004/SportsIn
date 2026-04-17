using SportsInBLL.DTOs;
using SportsInBLL.DTOs.Advertisements;
using SportsInBLL.DTOs.Courses;
using SportsInBLL.DTOs.Posts;
using SportsInBLL.DTOs.Shared;

namespace SportsInBLL.Interfaces
{
    public interface IAdvertisementService
    {
        Task<AuthResponseDto> CreateAdAsync(AdFormDto dto, string userId);
        Task<AuthResponseDto> UpdateAdAsync(Guid adId, AdFormDto dto, string userId);
        Task<AuthResponseDto> DeleteAdAsync(Guid adId, string userId);
        Task<AdResponseDto?> GetAdByIdAsync(Guid adId, string userId);
        Task IncrementAdViewCountAsync(Guid adId, string userId);
        Task IncrementAdClickCountAsync(Guid adId, string userId);
        Task<PagedResultDto<AdResponseDto>> GetDiscoveryFeedAsync(string userId, int pageNumber = 1, int pageSize = 10);
        Task<PagedResultDto<AdResponseDto>> GetUserAdsAsync(string userId,
            bool? isActive = null,
            string? searchTerm = null,
            int? sportTypeId = null,
            int pageNumber = 1,
            int pageSize = 10);
        Task<AdDashboardDto> GetAdvertiserDashboardAsync(string userId, Guid? adId = null);
        Task<AuthResponseDto> ToggleAdStatusAsync(Guid adId, string userId);

        // Likes & Comments
        Task<AuthResponseDto> ToggleLikeAsync(Guid adId, string userId);
        Task<AuthResponseDto> AddCommentAsync(Guid adId, string userId, string text);
        Task<AuthResponseDto> UpdateCommentAsync(Guid commentId, string userId, CommentFormDto model);
        Task<AuthResponseDto> DeleteCommentAsync(Guid commentId, string userId);
        Task<PagedResultDto<AdCommentResponseDto>> GetAdCommentsPagedAsync(Guid adId, int pageNumber = 1, int pageSize = 10);
        Task<PagedResultDto<AdLikerResponseDto>> GetAdLikesPagedAsync(Guid adId, int pageNumber = 1, int pageSize = 10);


        // AdProgressAsync
        Task<AuthResponseDto> UpdateAdProgressAsync(Guid adId, ProgressUpdateDto dto, string userId);
    }
}
