using SportsInBLL.DTOs.Profile_DTOs;
using SportsInBLL.DTOs.Shared;
using System.Threading.Tasks;

namespace SportsInBLL.Interfaces
{
    /// <summary>
    /// Interface for social interactions including Follow/Unfollow 
    /// and Connection Request management.
    /// </summary>
    public interface ISocialService
    {
        // Follow Actions - Now returns bool for simplicity
        Task<bool> ToggleFollowAsync(string observerId, string targetId);

        // Connection Actions - Now returns bool for simplicity
        Task<bool> SendConnectionRequestAsync(string senderId, string receiverId);
        Task<bool> RespondToConnectionRequestAsync(string userId, string senderId, string status);
        Task<bool> RemoveConnectionAsync(string userId, string targetId);

        Task<PagedResultDto<UserConnectionDto>> GetAllConnectionsRequestsAsync(string userId, int pageNumber, int pageSize);

        Task<PagedResultDto<SocialUserListItemDto>> GetFollowersAsync(string userId, string currentUserId, int pageNumber, int pageSize);
        Task<PagedResultDto<SocialUserListItemDto>> GetFollowingAsync(string userId, string currentUserId, int pageNumber, int pageSize);
        Task<PagedResultDto<SocialUserListItemDto>> GetConnectionsAsync(string userId, string currentUserId, int pageNumber, int pageSize);
    }
}