using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SportsInBLL.DTOs.AdminDashBoard;
using SportsInBLL.Interfaces.AdminDashBoard;
using SportsInDAL.Data;
using System.Security.Claims;

namespace SportsInPL.Controllers.AdminDashBoard
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = SeedData.Roles.Admin)] //Protection: Only Admins can access
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;
        private string CurrentAdminId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";


        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        /// <summary>
        /// Retrieves aggregated KPIs and statistics for the main dashboard overview.
        /// </summary>
        [HttpGet("dashboard/kpis")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var stats = await _adminService.GetDashboardStatsAsync();
            return Ok(stats);
        }

        // =====================================================================
        // USERS MANAGEMENT ENDPOINTS
        // =====================================================================

        /// <summary>
        /// Retrieves analytics specifically designed for the Users Management page charts.
        /// </summary>
        [HttpGet("users/analytics")]
        public async Task<IActionResult> GetUsersAnalytics()
        {
            var analytics = await _adminService.GetUsersAnalyticsAsync();
            return Ok(analytics);
        }

        /// <summary>
        /// Retrieves a paginated and filtered list of all users in the system.
        /// </summary>
        [HttpGet("users")]
        public async Task<IActionResult> GetUsersList([FromQuery] AdminUserFilterDto filter, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _adminService.GetUsersListAsync(filter, pageNumber, pageSize);
            return Ok(result);
        }

        /// <summary>
        /// Toggles the 'Verified' status (Blue Tick) for a specific user.
        /// </summary>
        [HttpPut("users/{targetUserId}/toggle-verification")]
        public async Task<IActionResult> ToggleVerification(string targetUserId)
        {
            if (string.IsNullOrEmpty(CurrentAdminId)) return Unauthorized(new { message = "Admin ID is missing from token." });

            var success = await _adminService.ToggleUserVerificationAsync(targetUserId, CurrentAdminId);

            if (success) return Ok(new { message = "Verification status updated successfully." });
            return BadRequest(new { message = "Failed to update verification status or user not found." });
        }

        /// <summary>
        /// Toggles the 'Banned' status for a specific user.
        /// Prevents the user from logging in or using the system.
        /// </summary>
        [HttpPut("users/{targetUserId}/toggle-ban")]
        public async Task<IActionResult> ToggleBan(string targetUserId)
        {
            if (string.IsNullOrEmpty(CurrentAdminId)) return Unauthorized(new { message = "Admin ID is missing from token." });

            var success = await _adminService.ToggleUserBanAsync(targetUserId, CurrentAdminId);

            if (success) return Ok(new { message = "Ban status updated successfully." });
            return BadRequest(new { message = "Failed to update ban status. Admins cannot ban themselves." });
        }


        [HttpPost("broadcast")]
        public async Task<IActionResult> BroadcastMessage([FromBody] BroadcastRequestDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.Message))
                return BadRequest(new { message = "Title and Message are required." });

            if (string.IsNullOrEmpty(CurrentAdminId)) return Unauthorized();

            var success = await _adminService.BroadcastSystemNotificationAsync(dto.Title, dto.Message, CurrentAdminId);

            if (success) return Ok(new { message = "Broadcast sent successfully to all users." });
            return StatusCode(500, new { message = "Failed to send broadcast." });
        }

        // =====================================================================
        // CONTENT MODERATION ENDPOINTS
        // =====================================================================

        /// <summary>
        /// Retrieves a paginated list of platform content based on the requested type.
        /// Content Types: "Post", "Advertisement", "Opportunity", "Course".
        /// </summary>
        [HttpGet("content")]
        public async Task<IActionResult> GetPlatformContent([FromQuery] string contentType, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _adminService.GetPlatformContentAsync(contentType, pageNumber, pageSize);
            return Ok(result);
        }

        /// <summary>
        /// Toggles the 'IsActive' status of a specific content (Deactivate/Activate).
        /// Hides it from the main feeds without permanently deleting it.
        /// </summary>
        [HttpPut("content/{contentType}/{contentId}/toggle-status")]
        public async Task<IActionResult> ToggleContentStatus(string contentType, Guid contentId)
        {
            if (string.IsNullOrEmpty(CurrentAdminId)) return Unauthorized();

            var success = await _adminService.ToggleContentStatusAsync(contentType, contentId, CurrentAdminId);

            if (success) return Ok(new { message = "Content status updated successfully." });
            return BadRequest(new { message = "Failed to update content status. Content may not exist." });
        }

        /// <summary>
        /// Applies a Soft Delete to the specific content (IsDeleted = true).
        /// Removes it completely from all user views.
        /// </summary>
        [HttpDelete("content/{contentType}/{contentId}")]
        public async Task<IActionResult> DeleteContent(string contentType, Guid contentId)
        {
            if (string.IsNullOrEmpty(CurrentAdminId)) return Unauthorized();

            var success = await _adminService.DeleteContentAsync(contentType, contentId, CurrentAdminId);

            if (success) return Ok(new { message = "Content deleted successfully." });
            return BadRequest(new { message = "Failed to delete content. It may have already been deleted." });
        }
    }
}
    
