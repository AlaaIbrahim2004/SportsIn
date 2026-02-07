using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsInBLL.DTOs;
using SportsInBLL.DTOs.Profile_DTOs;
using SportsInBLL.Interfaces;
using SportsInDAL.Data.Entities;
using SportsInDAL.Data.Entities.Enums;
using SportsInDAL.Data.Entities.Profile;
using SportsInDAL.Repositories;
using SportsInDAL.Repositories.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SportsInBLL.Services
{
    public class ProfileService:IProfileService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<AppUser> _userManager;

        public ProfileService(IUnitOfWork unitOfWork, UserManager<AppUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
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
                        dto.Sports = new List<string> { player.SportType.ToString() };
                    }
                    break;

                case "Coach":
                    var coach = await _unitOfWork.GetRepository<Coach>().GetQueryable()
                        .FirstOrDefaultAsync(c => c.AppUserId == user.Id);
                    if (coach != null)
                    {
                        dto.YearsOfExperience = coach.Experience_Years;
                        dto.Specialization = coach.Specialist;
                        dto.Sports = new List<string> { coach.SportType.ToString() };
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
                            .Select(cst => cst.SportType.ToString())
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
                        dto.Sports = new List<string> { scout.SportType.ToString() };
                    }
                    break;
                case "Institute":
                    var institute = await _unitOfWork.GetRepository<Institute>().GetQueryable()
                        .FirstOrDefaultAsync(i => i.AppUserId == user.Id);
                    if (institute != null)
                    {
                        dto.Industry = institute.Industry;
                        dto.Sports = new List<string> { institute.SportType.ToString() };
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
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null) return false;

                // Handle Name Splitting: Split by first space
                if (!string.IsNullOrWhiteSpace(model.FullName))
                {
                    var nameParts = model.FullName.Trim().Split(' ', 2);
                    user.Name.FirstName = nameParts[0];
                    user.Name.SecondName = nameParts.Length > 1 ? nameParts[1] : string.Empty;
                }
                //user.Location = model.Location;
                user.Bio = model.Bio ?? user.Bio;
                user.Gender=model.Gender;

                if (!string.IsNullOrEmpty(model.ProfilePictureUrl))
                    user.ProfilePicture = model.ProfilePictureUrl;

                var identityResult = await _userManager.UpdateAsync(user);
                if (!identityResult.Succeeded) return false;

                // 2. Update Role-Specific Sub-table
                var roles = await _userManager.GetRolesAsync(user);
                var userType = roles.FirstOrDefault();

                await UpdateSpecificProfileTableAsync(userId, model, userType);

                // Save changes to sub-tables (PlayerProfile, CoachProfile, etc.)
                return await _unitOfWork.CompleteAsync() > 0 || identityResult.Succeeded;
            }
            catch (Exception) { return false; }
        }

        private async Task UpdateSpecificProfileTableAsync(string userId, UserProfileDto model, string? userType)
        {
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
                    }
                    break;

                case "Coach":
                    var coach = await _unitOfWork.GetRepository<Coach>().GetQueryable()
                        .FirstOrDefaultAsync(c => c.AppUserId == userId);
                    if (coach != null)
                    {
                        coach.Experience_Years = model.YearsOfExperience ?? coach.Experience_Years;
                        coach.Specialist = model.Specialization ?? coach.Specialist;
                    }
                    break;

                  case "Club":
                    var club = await _unitOfWork.GetRepository<Club>().GetQueryable()
                        .FirstOrDefaultAsync(c => c.ApplicationUser.Name.FirstName == model.FullName); // Example logic
                    if (club != null)
                    {
                        club.Foundation_Date = model.FoundationDate ?? club.Foundation_Date;

                        // Handle Club Sports Update (Adding/Syncing sports)
                        //if (model.Sports != null && model.Sports.Any())
                        //{
                        //    // 1. Remove old sports
                        //    var existingSports = await _unitOfWork.GetRepository<ClubSportType>().GetQueryable()
                        //        .Where(cs => cs.ClubId == club.ClubId)
                        //        .ToListAsync();

                        //    foreach (var oldSport in existingSports)
                        //        _unitOfWork.GetRepository<ClubSportType>().Delete(oldSport);

                        //    // 2. Add new ones
                        //    foreach (var sportId in model.Sports)
                        //    {
                        //        await _unitOfWork.GetRepository<ClubSportType>().AddAsync(new ClubSportType
                        //        {
                        //            ClubId = club.ClubId,
                        //            SportTypeId = model.Sport                                });
                        //    }
                        //}
                    }
                    break;

                case "Scout":
                    var scout = await _unitOfWork.GetRepository<Scout>().GetQueryable()
                        .FirstOrDefaultAsync(s => s.AppUserId == userId);
                    if (scout != null)
                    {
                        scout.Experience_Years = model.YearsOfExperience ?? scout.Experience_Years;
                        // Add other scout specific fields if they exist in UserProfileDto
                    }
                    break;

                case "Institute":
                    var institute = await _unitOfWork.GetRepository<Institute>().GetQueryable()
                        .FirstOrDefaultAsync(i => i.AppUserId == userId);
                    if (institute != null)
                    {
                        institute.Industry = model.Industry ?? institute.Industry;
                    }
                    break;




            }

        }
    }

}