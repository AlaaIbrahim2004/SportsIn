using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SportsInBLL.DTOs.AdminDashBoard;
using SportsInBLL.Interfaces.AdminDashBoard;
using SportsInDAL.Data;

namespace SportsInPL.Controllers.AdminDashBoard
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = SeedData.Roles.Admin)] //Protection: Only Admins can access
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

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
            var currentAdminId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
            var success = await _adminService.ToggleUserVerificationAsync(targetUserId, currentAdminId!);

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
            var currentAdminId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
            var success = await _adminService.ToggleUserBanAsync(targetUserId, currentAdminId!);

            if (success) return Ok(new { message = "Ban status updated successfully." });
            return BadRequest(new { message = "Failed to update ban status. Admins cannot ban themselves." });
        }
    }
}
