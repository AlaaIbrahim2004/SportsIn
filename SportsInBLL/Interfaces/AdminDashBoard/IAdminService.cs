using SportsInBLL.DTOs.AdminDashBoard;
using SportsInBLL.DTOs.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.Interfaces.AdminDashBoard
{
    public interface IAdminService
    
    {
        Task<DashboardKpiDto> GetDashboardStatsAsync();

        Task<PagedResultDto<AdminUserListDto>> GetUsersListAsync(AdminUserFilterDto filter, int pageNumber = 1, int pageSize = 10);

        Task<bool> ToggleUserVerificationAsync(string userId, string adminId);

        Task<bool> ToggleUserBanAsync(string targetUserId, string adminId);

        Task<UsersAnalyticsDto> GetUsersAnalyticsAsync();

        Task<bool> BroadcastSystemNotificationAsync(string title, string message, string adminId);

        // =====================================================================
        // CONTENT MODERATION METHODS
        // =====================================================================
        Task<PagedResultDto<AdminContentListDto>> GetPlatformContentAsync(string contentType, int pageNumber = 1, int pageSize = 10);
        Task<bool> ToggleContentStatusAsync(string contentType, Guid contentId, string adminId);
        Task<bool> DeleteContentAsync(string contentType, Guid contentId, string adminId);
    }

}

