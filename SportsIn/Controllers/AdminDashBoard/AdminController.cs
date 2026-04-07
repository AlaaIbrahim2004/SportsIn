using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SportsInBLL.Interfaces.AdminDashBoard;
using SportsInDAL.Data;

namespace SportsInPL.Controllers.AdminDashBoard
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = SeedData.Roles.Admin)] // 🌟 Protection: Only Admins can access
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
    }
}
