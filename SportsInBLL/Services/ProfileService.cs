using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SportsInBLL.DTOs.Profile_DTOs;
using SportsInBLL.Interfaces;
using SportsInDAL.Data.Entities;
using SportsInDAL.Data.Entities.Enums;
using SportsInDAL.Data.Entities.Profile;
using SportsInDAL.Repositories;

namespace SportsInBLL.Services
{
    public class ProfileService : IProfileService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<AppUser> _userManager;
        private readonly ICloudinaryService _cloudinaryService;
        private readonly IRecommendationService _recommendationService;
        public ProfileService(IUnitOfWork unitOfWork, UserManager<AppUser> userManager, ICloudinaryService cloudinaryService, IRecommendationService recommendationService)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _cloudinaryService = cloudinaryService;
            _recommendationService = recommendationService;
        }

        /// <summary>
        /// Fetches full profile data based on UserType and calculates social states.
        /// </summary>
        public async Task<UserProfileDto?> GetProfileAsync(string targetUserId, string currentUserId)
        {
            try
            {  // 1. Fetch only the core User data first (No Joins yet!)
                // This is much faster than Including 5 tables
                var user = await _userManager.FindByIdAsync(targetUserId);
                if (user == null) return null;

                var roles = await _userManager.GetRolesAsync(user);
                var userType = roles.FirstOrDefault() ?? "User";

                // 2. Count Social Stats
                var followers = await _unitOfWork.GetRepository<UserFollower>().GetQueryable()
                    .CountAsync(f => f.TargetId == targetUserId);

                var following = await _unitOfWork.GetRepository<UserFollower>().GetQueryable()
                    .CountAsync(f => f.ObserverId == targetUserId);

                var connections = await _unitOfWork.GetRepository<UserConnection>().GetQueryable()
                    .CountAsync(c => c.Status == "Accepted" && (c.SenderId == targetUserId || c.ReceiverId == targetUserId));

                // 3. Check Relationship State with Current User
                var isFollowed = await _unitOfWork.GetRepository<UserFollower>().GetQueryable()
                    .AnyAsync(f => f.ObserverId == currentUserId && f.TargetId == targetUserId);

                var conn = await _unitOfWork.GetRepository<UserConnection>().GetQueryable()
                    .FirstOrDefaultAsync(c => (c.SenderId == currentUserId && c.ReceiverId == targetUserId) ||
                                              (c.SenderId == targetUserId && c.ReceiverId == currentUserId));

                // 4. Map to Flat DTO
                var dto = new UserProfileDto
                {
                    UserId = user.Id,
                    FullName = $"{user.Name.FirstName} {user.Name.SecondName}",
                    Bio = user.Bio,
                    UserType = userType,
                    ProfilePictureUrl = user.ProfilePicture,
                    FollowersCount = FormatCount(followers),
                    FollowingCount = FormatCount(following),
                    ConnectionsCount = FormatCount(connections),
                    IsOwner = targetUserId == currentUserId,
                    IsFollowedByMe = isFollowed,
                    ConnectionStatus = conn?.Status
                };

                // 5. THE PERFORMANCE FIX: Only load the specific profile needed based on the Role
                await LoadSpecificProfileDataAsync(user, dto, userType);

                return dto;
            }
            catch (Exception)
            {
                return null;
            }
        }

        private async Task LoadSpecificProfileDataAsync(AppUser user, UserProfileDto dto, string userType)
        {
            switch (userType)
            {
                case "Player":
                    var player = await _unitOfWork.GetRepository<Player>().GetQueryable()
                        .FirstOrDefaultAsync(p => p.AppUserId == user.Id);
                    if (player != null)
                    {
                        dto.Height = player.Height;
                        dto.Weight = player.Weight;
                        dto.Position = player.Position;
                        dto.Age = player.Age;
                        dto.Gender = user.Gender;
                        dto.Sports = new List<int> { (int)player.SportType };
                    }
                    break;

                case "Coach":
                    var coach = await _unitOfWork.GetRepository<Coach>().GetQueryable()
                        .FirstOrDefaultAsync(c => c.AppUserId == user.Id);
                    if (coach != null)
                    {
                        dto.YearsOfExperience = coach.Experience_Years;
                        dto.Specialization = coach.Specialist;
                        dto.Sports = new List<int> { (int)coach.SportType };
                    }
                    break;

                case "Club":
                    var club = await _unitOfWork.GetRepository<Club>().GetQueryable()
                        .FirstOrDefaultAsync(c => c.AppUserId == user.Id);
                    if (club != null)
                    {
                        dto.FoundationDate = club.Foundation_Date;
                        var clubSports = await _unitOfWork.GetRepository<ClubSportType>().GetQueryable()
                            .Where(cst => cst.ClubId == club.ClubId)
                            .Select(cst => (cst.SportTypeId))
                            .ToListAsync();
                        dto.Sports = clubSports!;
                        // For clubs, we might fetch their sports from a junction table if needed
                    }
                    break;
                case "Scout":
                    var scout = await _unitOfWork.GetRepository<Scout>().GetQueryable()
                        .FirstOrDefaultAsync(s => s.AppUserId == user.Id);
                    if (scout != null)
                    {
                        dto.YearsOfExperience = scout.Experience_Years;
                        dto.Sports = new List<int> { (int)scout.SportType };
                    }
                    break;
                case "Institute":
                    var institute = await _unitOfWork.GetRepository<Institute>().GetQueryable()
                        .FirstOrDefaultAsync(i => i.AppUserId == user.Id);
                    if (institute != null)
                    {
                        dto.Industry = institute.Industry;
                        dto.Sports = new List<int> { (int)institute.SportType };
                    }
                    break;
            }
        }

        private string FormatCount(int count)
        {
            if (count >= 1000000) return (count / 1000000.0).ToString("1") + "M";
            if (count >= 1000) return (count / 1000.0).ToString("1") + "K";
            return count.ToString();
        }

        public async Task<bool> UpdateProfileAsync(string userId, UserProfileDto model)
        {
            try
            {
                // 1. Update Common ApplicationUser Data
                var user = await _unitOfWork.GetRepository<AppUser>().GetQueryable()
                    .FirstOrDefaultAsync(u => u.Id == userId);
                if (user == null) return false;

                // Handle Name Splitting: Split by first space
                if (!string.IsNullOrWhiteSpace(model.FullName))
                {
                    var nameParts = model.FullName.Trim().Split(' ', 2);
                    user.Name.FirstName = nameParts[0];
                    user.Name.SecondName = nameParts.Length > 1 ? nameParts[1] : string.Empty;
                }

                //user.Location = model.Location ?? user.Location; 
                user.Bio = model.Bio ?? user.Bio;
                user.Gender = model.Gender;

                // 3. Handle Profile Picture Upload via Cloudinary
                if (model.ProfileImage != null)
                {
                    var uploadedUrl = await _cloudinaryService.UploadImageAsync(model.ProfileImage);
                    if (!string.IsNullOrEmpty(uploadedUrl))
                    {
                        user.ProfilePicture = uploadedUrl;
                    }
                }
                else if (!string.IsNullOrEmpty(model.ProfilePictureUrl))
                {
                    user.ProfilePicture = model.ProfilePictureUrl;
                }

                _unitOfWork.GetRepository<AppUser>().Update(user);

                // 2. Update Role-Specific Sub-table AND get new labels
                var roles = await _userManager.GetRolesAsync(user);
                var userType = roles.FirstOrDefault() ?? "Other";

                // ★★★ هنا الدالة بقت بترجع الـ Labels الجديدة وبتاخد الـ user object
                var newLabels = await UpdateSpecificProfileTableAsync(userId, model, userType, user);

                // Save changes to sub-tables
                bool isSaved = await _unitOfWork.CompleteAsync() > 0;

                // ★★★ تحديث جورس بعد نجاح الحفظ ★★★
                if (isSaved && !string.IsNullOrEmpty(newLabels))
                {
                    var labelsList = newLabels.Split(',').ToList();

                    try
                    {
                        // 1. تحديث اليوزر (لازم await)
                        await _recommendationService.SyncUserAsync(userId, newLabels);

                        // 2. تحديث الـ Item (لازم await)
                        if (userType != "Other" && userType != "User")
                        {
                            await _recommendationService.SyncItemAsync(userId, new List<string> { "profile" }, labelsList);
                        }
                    }
                    catch (Exception ex)
                    {
                        // هنا ممكن نعمل Log للإيرور لو جورس ماردش، بس اليوزر مش هيتأثر
                        Console.WriteLine($"Gorse Update Failed: {ex.Message}");
                    }
                }

                return isSaved;
            }
            catch (Exception) { return false; }
        }

        // غيرنا الـ Return type لـ Task<string> وضفنا AppUser user في البارامترز
        private async Task<string> UpdateSpecificProfileTableAsync(string userId, UserProfileDto model, string? userType, AppUser user)
        {
            string updatedLabels = "";

            switch (userType)
            {
                case "Player":
                    var player = await _unitOfWork.GetRepository<Player>().GetQueryable()
                        .FirstOrDefaultAsync(p => p.AppUserId == userId);
                    if (player != null)
                    {
                        player.Height = model.Height ?? player.Height;
                        player.Weight = model.Weight ?? player.Weight;
                        player.Position = model.Position ?? player.Position;
                        player.Age = model.Age ?? player.Age;
                        if (model.Sports != null && model.Sports.Any())
                            player.SportType = (SportType)model.Sports.First();

                        // --- إعادة بناء الـ Labels للاعب ---
                        var playerLabels = new List<string>
                        {
                            "Profile",
                            "Role_Player",
                            $"Sport_{player.SportType}",
                            $"Gender_{user.Gender.ToString()}",
                            $"Club_{player.Club.ToString()}",
                            !string.IsNullOrEmpty(player.Position) ? $"Position_{player.Position.Replace(" ", "")}" : null,
                            !string.IsNullOrEmpty(user.Location) ? $"Location_{user.Location.Replace(" ", "")}" : null
                        }.Where(l => !string.IsNullOrEmpty(l)).ToList();

                        player.GorseLabels = string.Join(",", playerLabels);
                        updatedLabels = player.GorseLabels;
                        // -----------------------------------

                        _unitOfWork.GetRepository<Player>().Update(player);
                    }
                    break;

                case "Coach":
                    var coach = await _unitOfWork.GetRepository<Coach>().GetQueryable()
                        .FirstOrDefaultAsync(c => c.AppUserId == userId);
                    if (coach != null)
                    {
                        coach.Experience_Years = model.YearsOfExperience ?? coach.Experience_Years;
                        coach.Specialist = model.Specialization ?? coach.Specialist;
                        if (model.Sports != null && model.Sports.Any())
                            coach.SportType = (SportType)model.Sports.First();

                        // --- إعادة بناء الـ Labels للمدرب ---
                        var coachLabels = new List<string>
                        {
                            "Profile",
                            "Role_Coach",
                            $"Sport_{coach.SportType}",
                            $"Club_{coach.Club.ToString()}",
                            !string.IsNullOrEmpty(user.Location) ? $"Location_{user.Location.Replace(" ", "")}" : null
                        }.Where(l => !string.IsNullOrEmpty(l)).ToList();

                        coach.GorseLabels = string.Join(",", coachLabels);
                        updatedLabels = coach.GorseLabels;
                        // -----------------------------------

                        _unitOfWork.GetRepository<Coach>().Update(coach);
                    }
                    break;

                case "Club":
                    var club = await _unitOfWork.GetRepository<Club>().GetQueryable()
                        .FirstOrDefaultAsync(c => c.AppUserId == userId);
                    if (club != null)
                    {
                        club.Foundation_Date = model.FoundationDate ?? club.Foundation_Date;

                        // --- إعادة بناء الـ Labels للنادي ---
                        var clubLabels = new List<string>
                        {
                            "Profile",
                            "Role_Club",
                            !string.IsNullOrEmpty(user.Name.FirstName) ? $"Club_{user.Name.FirstName.Replace(" ", "")}" : null,
                            !string.IsNullOrEmpty(user.Location) ? $"Location_{user.Location.Replace(" ", "")}" : null
                        }.Where(l => !string.IsNullOrEmpty(l)).ToList();

                        club.GorseLabels = string.Join(",", clubLabels);
                        updatedLabels = club.GorseLabels;
                        // -----------------------------------

                        _unitOfWork.GetRepository<Club>().Update(club);

                        // Handle Club Sports Update
                        if (model.Sports != null && model.Sports.Any())
                        {
                            var existingSports = await _unitOfWork.GetRepository<ClubSportType>().GetQueryable()
                                .Where(cs => cs.ClubId == club.ClubId)
                                .ToListAsync();

                            foreach (var oldSport in existingSports)
                                _unitOfWork.GetRepository<ClubSportType>().Delete(oldSport);

                            foreach (var sportId in model.Sports)
                            {
                                await _unitOfWork.GetRepository<ClubSportType>().AddAsync(new ClubSportType
                                {
                                    ClubId = club.ClubId,
                                    SportTypeId = sportId
                                });
                            }
                        }
                    }
                    break;

                case "Scout":
                    var scout = await _unitOfWork.GetRepository<Scout>().GetQueryable()
                        .FirstOrDefaultAsync(s => s.AppUserId == userId);
                    if (scout != null)
                    {
                        scout.Experience_Years = model.YearsOfExperience ?? scout.Experience_Years;
                        if (model.Sports != null && model.Sports.Any())
                            scout.SportType = (SportType)model.Sports.First();

                        // --- إعادة بناء الـ Labels للكشاف ---
                        var scoutLabels = new List<string>
                        {
                            "Profile",
                            "Role_Scout",
                            $"Sport_{scout.SportType}",
                            !string.IsNullOrEmpty(user.Location) ? $"Location_{user.Location.Replace(" ", "")}" : null
                        }.Where(l => !string.IsNullOrEmpty(l)).ToList();

                        scout.GorseLabels = string.Join(",", scoutLabels);
                        updatedLabels = scout.GorseLabels;
                        // -----------------------------------

                        _unitOfWork.GetRepository<Scout>().Update(scout);
                    }
                    break;

                case "Institute":
                    var institute = await _unitOfWork.GetRepository<Institute>().GetQueryable()
                        .FirstOrDefaultAsync(i => i.AppUserId == userId);
                    if (institute != null)
                    {
                        institute.Industry = model.Industry ?? institute.Industry;
                        if (model.Sports != null && model.Sports.Any())
                            institute.SportType = (SportType)model.Sports.First();

                        // --- إعادة بناء الـ Labels للمؤسسة ---
                        var instituteLabels = new List<string>
                        {
                            "Profile",
                            "Role_Institute",
                            !string.IsNullOrEmpty(institute.Industry) ? $"Industry_{institute.Industry.Replace(" ", "")}" : null,
                            !string.IsNullOrEmpty(user.Location) ? $"Location_{user.Location.Replace(" ", "")}" : null
                        }.Where(l => !string.IsNullOrEmpty(l)).ToList();

                        institute.GorseLabels = string.Join(",", instituteLabels);
                        updatedLabels = institute.GorseLabels;
                        // -----------------------------------

                        _unitOfWork.GetRepository<Institute>().Update(institute);
                    }
                    break;
            }

            return updatedLabels;
        }

        #region Recommendation

        public async Task<List<UserProfileDto>> GetRecommendedProfilesFeedAsync(string currentUserId, string category = "profile", int count = 10)
        {
            var gorseItemIds = await _recommendationService.GetRecommendationsAsync(currentUserId, category, count);

            if (gorseItemIds == null || !gorseItemIds.Any())
            {
                int popularCount = count / 2;
                int latestCount = count - popularCount;

                var popularIds = await _recommendationService.GetPopularAsync(category, popularCount);
                var latestIds = await _recommendationService.GetLatestAsync(category, latestCount);

                gorseItemIds = popularIds.Concat(latestIds).Distinct().ToList();
            }

            var recommendedProfiles = new List<UserProfileDto>();

            foreach (var gorseId in gorseItemIds)
            {
                var targetUserId = gorseId.Split('_').LastOrDefault();

                if (string.IsNullOrEmpty(targetUserId) || targetUserId == currentUserId)
                    continue;

                var profileDto = await GetProfileAsync(targetUserId, currentUserId);

                if (profileDto != null)
                {
                    recommendedProfiles.Add(profileDto);
                }
            }

            return recommendedProfiles;
        }
        #endregion
    }

}