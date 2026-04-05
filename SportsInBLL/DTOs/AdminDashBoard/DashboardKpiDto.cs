using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.DTOs.AdminDashBoard
{
    /// <summary>
    /// Data Transfer Object containing aggregated KPIs for the Admin Dashboard.
    /// </summary>
    public class DashboardKpiDto
    {
        // --- Top KPI Cards ---
        public int TotalUsers { get; set; }
        public decimal TotalPlatformRevenue { get; set; }
        public int ActiveOpportunities { get; set; }
        public int TotalCourses { get; set; }

        // --- Additional Platform Metrics ---
        public int ActiveAds { get; set; }
        public int TotalPosts { get; set; }

        // --- Market Balance Chart Data (User Distribution) ---
        public int TotalPlayers { get; set; }
        public int TotalClubs { get; set; }
        public int TotalCoaches { get; set; }
        public int TotalScouts { get; set; }
        public int TotalInstitutes { get; set; }
    }
}
