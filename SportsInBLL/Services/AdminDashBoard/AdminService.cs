using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SportsInBLL.DTOs.AdminDashBoard;
using SportsInBLL.Interfaces.AdminDashBoard;
using SportsInDAL.Data.Entities;
using SportsInDAL.Data.Entities.Advertisements;
using SportsInDAL.Data.Entities.Courses;
using SportsInDAL.Data.Entities.Enums.Payments;
using SportsInDAL.Data.Entities.Opportunities;
using SportsInDAL.Data.Entities.Payments;
using SportsInDAL.Data.Entities.Posts;
using SportsInDAL.Repositories;


namespace SportsInBLL.Services.AdminDashBoard
{
    /// <summary>
    /// Service responsible for aggregating data for the Admin Dashboard.
    /// </summary>
    public class AdminService : IAdminService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<AppUser> _userManager;

        public AdminService(IUnitOfWork unitOfWork, UserManager<AppUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        public async Task<DashboardKpiDto> GetDashboardStatsAsync()
        {
            // 1. User Distribution Stats (For the Pie Chart - 4 Categories)
            var totalUsers = await _userManager.Users.CountAsync();
            var totalPlayers = await _unitOfWork.GetRepository<Player>().GetQueryable().CountAsync();
            var totalClubs = await _unitOfWork.GetRepository<Club>().GetQueryable().CountAsync();
            var totalInstitutes = await _unitOfWork.GetRepository<Institute>().GetQueryable().CountAsync();
            var totalCoaches = await _unitOfWork.GetRepository<Coach>().GetQueryable().CountAsync();
            var totalScouts = await _unitOfWork.GetRepository<Scout>().GetQueryable().CountAsync();

            // 2. Active Content Metrics (Opportunities, Courses, Ads, Posts)
            var activeOpps = await _unitOfWork.GetRepository<Opportunity>().GetQueryable()
                .CountAsync(o => o.IsActive && !o.IsDeleted);

            var totalCourses = await _unitOfWork.GetRepository<Course>().GetQueryable()
                .CountAsync(c => !c.IsDeleted);

            var activeAds = await _unitOfWork.GetRepository<Advertisement>().GetQueryable()
                .CountAsync(a => a.IsActive && !a.IsDeleted);

            var totalPosts = await _unitOfWork.GetRepository<Post>().GetQueryable()
                .CountAsync(p => !p.IsDeleted);

            // 3. Precise Revenue Calculation (From Transactions Table)
            // Summing the Amount for all transactions with a 'Completed' status
            var totalRevenue = await _unitOfWork.GetRepository<Transaction>().GetQueryable()
                .Where(t => t.Status == TransactionStatus.Completed)
                .SumAsync(t => (decimal?)t.Amount) ?? 0m;

            // 4. Return the aggregated DTO
            return new DashboardKpiDto
            {
                // Top KPIs
                TotalUsers = totalUsers,
                TotalPlatformRevenue = totalRevenue,
                ActiveOpportunities = activeOpps,
                TotalCourses = totalCourses,
                ActiveAds = activeAds,
                TotalPosts = totalPosts,

                // Chart Data
                TotalPlayers = totalPlayers,
                TotalClubs = totalClubs,
                TotalCoaches = totalCoaches,
                TotalScouts = totalScouts,
                TotalInstitutes = totalInstitutes
            };
        }
    }
}