using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using SportsInBLL.DTOs.AdminDashBoard;
using SportsInBLL.DTOs.Shared;
using SportsInBLL.Interfaces;
using SportsInBLL.Interfaces.AdminDashBoard;
using SportsInDAL.Data.Entities;
using SportsInDAL.Data.Entities.Advertisements;
using SportsInDAL.Data.Entities.Courses;
using SportsInDAL.Data.Entities.Enums;
using SportsInDAL.Data.Entities.Enums.Notifications;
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
        private readonly IMemoryCache _cache;
        private readonly ILogger<AdminService> _logger;
        private readonly INotificationService _notificationService;
        private readonly IEmailSender _emailSender;

        public AdminService(
             IUnitOfWork unitOfWork,
             UserManager<AppUser> userManager,
             IMemoryCache cache,
             ILogger<AdminService> logger,
             INotificationService notificationService,
             IEmailSender emailSender)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _cache = cache;
            _logger = logger;
            _notificationService = notificationService;
            _emailSender = emailSender;
        }
        public async Task<DashboardKpiDto> GetDashboardStatsAsync()

        {
            const string cacheKey = "AdminDashboardKpis";

            var result = await _cache.GetOrCreateAsync(cacheKey, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);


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
            });
            return result ?? new DashboardKpiDto();
        }

        // =====================================================================
        // USERS MANAGEMENT LOGIC
        // =====================================================================

        public async Task<PagedResultDto<AdminUserListDto>> GetUsersListAsync(AdminUserFilterDto filter, int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                // 1. Base Query with NoTracking for ultimate read performance
                var query = _userManager.Users.AsNoTracking();

                // 2. Apply Dynamic Filters
                if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
                {
                    var term = filter.SearchTerm.ToLower().Trim();
                    // Ultimate Null Safety applied to the Where clause for SQL translation 
                    query = query.Where(u =>
                        (u.Email != null && u.Email.ToLower().Contains(term)) ||
                        (u.Name != null && ((u.Name.FirstName ?? "") + " " + (u.Name.SecondName ?? "")).ToLower().Contains(term))
                    );
                }

                // HasValue ensures the filter was actually provided by the client, 
                // Value extracts the inner boolean (true/false)
                if (filter.IsVerifiedOnly.HasValue && filter.IsVerifiedOnly.Value)
                    query = query.Where(u => u.IsVerified);

                if (filter.IsBannedOnly.HasValue && filter.IsBannedOnly.Value)
                    query = query.Where(u => u.IsBanned);

                if (!string.IsNullOrWhiteSpace(filter.UserType))
                {
                    var type = filter.UserType.ToLower();
                    if (type == "player") query = query.Where(u => u.PlayerProfile != null);
                    else if (type == "club") query = query.Where(u => u.ClubProfile != null);
                    else if (type == "coach") query = query.Where(u => u.CoachProfile != null);
                    else if (type == "scout") query = query.Where(u => u.ScoutProfile != null);
                    else if (type == "institute") query = query.Where(u => u.InstituteProfile != null);
                }

                var totalCount = await query.CountAsync();

                // 3. Projection: Smart SQL generation without pulling massive profile tables
                var items = await query
                    .OrderByDescending(u => u.IsVerified) // 1st Sort: Show verified users first logically
                    .ThenBy(u => u.Email)                 // 2nd Sort: Alphabetical order by email to ensure consistent pagination
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(u => new AdminUserListDto
                    {
                        Id = u.Id,
                        // Extreme Null Safety for string concatenation in memory 
                        FullName = u.Name != null
                            ? ((u.Name.FirstName ?? "") + (u.Name.SecondName != null ? " " + u.Name.SecondName : "")).Trim()
                            : "Unknown User",

                        Email = u.Email ?? "No Email",
                        ProfilePictureUrl = u.ProfilePicture,
                        IsVerified = u.IsVerified,
                        IsBanned = u.IsBanned,

                        // Resolving User Type directly in SQL without multiple JOINs
                        UserType = u.PlayerProfile != null ? "Player" :
                                   u.ClubProfile != null ? "Club" :
                                   u.CoachProfile != null ? "Coach" :
                                   u.ScoutProfile != null ? "Scout" :
                                   u.InstituteProfile != null ? "Institute" : "Other",
                    })
                    .ToListAsync();

                return new PagedResultDto<AdminUserListDto> { Items = items, TotalCount = totalCount, PageNumber = pageNumber, PageSize = pageSize };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching admin user list.");
                return new PagedResultDto<AdminUserListDto> { PageNumber = pageNumber, PageSize = pageSize };
            }
        }


        public async Task<bool> ToggleUserVerificationAsync(string targetUserId, string adminId)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(targetUserId);
                if (user == null) return false;

                // Toggle the state
                user.IsVerified = !user.IsVerified;

                var result = await _userManager.UpdateAsync(user);

                if (result.Succeeded)
                {
                    //  Audit Trail 
                    await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
                    {
                        AppUserId = adminId,
                        ActionType = user.IsVerified ? ActivityAction.Verify : ActivityAction.Unverify,
                        EntityType = ActivityEntity.User,
                        EntityId = targetUserId,
                        AdditionalInfo = $"Verification status changed to {user.IsVerified}"
                    });

                    await _unitOfWork.CompleteAsync();

                    //  In-App Notification Logic: Only notify if they got verified (not unverified) 
                    if (user.IsVerified)
                    {
                        await _notificationService.SendNotificationAsync(
                            receiverIds: new List<string> { targetUserId },
                            senderId: adminId,
                            title: "Account Verified \u2705", // Checkmark emoji
                            body: "Congratulations! Your account has been officially verified by SportsIn Administration.",
                            type: NotificationType.SystemAlert, // Assuming 11 is SystemAlert
                            relatedEntityId: targetUserId
                        );
                    }
                    _cache.Remove("AdminUsersAnalytics");
                    _cache.Remove("AdminDashboardKpis");
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling verification for user: {TargetUserId}", targetUserId);
                return false;
            }
        }
        public async Task<bool> ToggleUserBanAsync(string targetUserId, string adminId)
        {
            try
            {
                // Prevent Admin from banning themselves
                if (targetUserId == adminId) return false;

                var userToBan = await _userManager.FindByIdAsync(targetUserId);
                if (userToBan == null) return false;

                // Toggle ban status
                bool newBanStatus = !userToBan.IsBanned;

                //  High-Performance Update (ExecuteUpdateAsync) 
                var affectedRows = await _userManager.Users
                    .Where(u => u.Id == targetUserId)
                    .ExecuteUpdateAsync(s => s.SetProperty(u => u.IsBanned, newBanStatus));

                if (affectedRows > 0)
                {
                    //  Audit Trail 
                    await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
                    {
                        AppUserId = adminId,
                        ActionType = newBanStatus ? ActivityAction.Ban : ActivityAction.Unban,
                        EntityType = ActivityEntity.User,
                        EntityId = targetUserId,
                        AdditionalInfo = $"User Ban status changed to {newBanStatus}"
                    });

                    await _unitOfWork.CompleteAsync();

                    //  Email Logic: A banned user cannot read in-app notifications. We must EMAIL them. 
                    if (newBanStatus && !string.IsNullOrEmpty(userToBan.Email))
                    {
                        string emailSubject = "SportsIn Account Suspended \uD83D\uDEA8";
                        string emailBody = $@"
                            <h3>Account Suspension Notice</h3>
                            <p>Dear User,</p>
                            <p>Your account on SportsIn has been suspended due to violations of our Community Guidelines.</p>
                            <p>You will no longer be able to log in or access your data. If you believe this is a mistake, please reply to this email to contact our support team.</p>
                            <br>
                            <p>Regards,<br>SportsIn Administration</p>";

                        // Send the email in a "Fire and Forget" manner so it doesn't slow down the admin dashboard
                        _ = _emailSender.SendEmailAsync(userToBan.Email, emailSubject, emailBody)
                            .ContinueWith(t =>
                            {
                                if (t.IsFaulted) _logger.LogError(t.Exception, "Failed to send Ban Email to {Email}", userToBan.Email);
                            });
                    }
                    _cache.Remove("AdminUsersAnalytics");
                    _cache.Remove("AdminDashboardKpis");

                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling ban status for user: {TargetUserId}", targetUserId);
                return false;
            }
        }

        // Implementation of the Statistics function for the Users page 
        public async Task<UsersAnalyticsDto> GetUsersAnalyticsAsync()
        {
            const string cacheKey = "AdminUsersAnalytics";

            var resuult = await _cache.GetOrCreateAsync(cacheKey, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);

                var analytics = new UsersAnalyticsDto();

                // A- Platform Integrity Stats - 3 extremely fast Queries
                analytics.IntegrityStats.BannedUsers = await _userManager.Users.CountAsync(u => u.IsBanned);
                analytics.IntegrityStats.VerifiedUsers = await _userManager.Users.CountAsync(u => u.IsVerified && !u.IsBanned);
                analytics.IntegrityStats.NormalActiveUsers = await _userManager.Users.CountAsync(u => !u.IsVerified && !u.IsBanned);

                // B- Registration growth stats over the last 6 months (Registration Trend)
                var sixMonthsAgo = DateTime.UtcNow.AddMonths(-5); // Getting 6 months including the current month
                sixMonthsAgo = new DateTime(sixMonthsAgo.Year, sixMonthsAgo.Month, 1); // Starting from the first day of the month

                var trendData = await _userManager.Users
                    .Where(u => u.CreatedAt >= sixMonthsAgo)
                    .GroupBy(u => new { u.CreatedAt.Year, u.CreatedAt.Month })
                    .Select(g => new
                    {
                        Year = g.Key.Year,
                        Month = g.Key.Month,
                        Count = g.Count()
                    })
                    .ToListAsync();

                // Aggregate data so if a month has no registrations it returns 0 to avoid breaking the chart
                for (int i = 0; i < 6; i++)
                {
                    var targetMonth = DateTime.UtcNow.AddMonths(-5 + i);
                    var monthData = trendData.FirstOrDefault(d => d.Year == targetMonth.Year && d.Month == targetMonth.Month);

                    analytics.RegistrationTrend.Add(new MonthlyRegistrationDto
                    {
                        Month = targetMonth.ToString("MMM yyyy", new System.Globalization.CultureInfo("en-US")), // Example: "Oct 2025"
                        UserCount = monthData?.Count ?? 0
                    });
                }

                return analytics;
            });
            return resuult ?? new UsersAnalyticsDto();
        }

    }
}