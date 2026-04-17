using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SportsInBLL.DTOs.AdvancedSearch_DTOs;
using SportsInBLL.DTOs.Shared;
using SportsInBLL.Interfaces;
using SportsInDAL.Data.Entities;
using SportsInDAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.Services
{
    public class SearchService : ISearchService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<AppUser> _userManager;

        public SearchService(IUnitOfWork unitOfWork,UserManager<AppUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        public async Task<PagedResultDto<SearchResultDto>> ExploreUsersAsync(SearchFilterDto filter, int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var adminUsers = await _userManager.GetUsersInRoleAsync("Admin");
                var adminIds = adminUsers.Select(a => a.Id).ToList();
                // 1. Initialize Base Query & Include ALL Profile Types without Admin
                var query = _unitOfWork.GetRepository<AppUser>().GetQueryable()
                                       .Where(u => !adminIds.Contains(u.Id));
                // 2. --- DYNAMIC FILTERING LOGIC ---

                // Filter by Name
                if (!string.IsNullOrWhiteSpace(filter.Query))
                {
                    var searchTerm = filter.Query.ToLower();
                    query = query.Where(u => u.Name != null &&
                                             (( u.Name.FirstName != null && u.Name.FirstName.ToLower().Contains(searchTerm)) ||
                                              (u.Name.SecondName != null && u.Name.SecondName.ToLower().Contains(searchTerm))));
                }

                // Filter by Location
                if (!string.IsNullOrWhiteSpace(filter.Location))
                {
                    var locationTerm = filter.Location.ToLower();
                    query = query.Where(u => u.Location.ToLower().Contains(locationTerm));
                }

                // Filter by User Role/Type (Expanded to cover all entities)
                if (!string.IsNullOrWhiteSpace(filter.UserType))
                {
                    var type = filter.UserType.ToLower();
                    if (type == "player")
                        query = query.Where(u => u.PlayerProfile != null);
                    else if (type == "coach")
                        query = query.Where(u => u.CoachProfile != null);
                    else if (type == "club")
                        query = query.Where(u => u.ClubProfile != null);
                    else if (type == "scout")
                        query = query.Where(u => u.ScoutProfile != null);
                    else if (type == "institute")
                        query = query.Where(u => u.InstituteProfile != null);
                }

                // Filter by Age (Applicable to Players and Coaches)
                // SENIOR NOTE: Ensure 'Age' property exists in 'Coach' Entity in the DB!
                if (filter.MinAge.HasValue)
                {
                    query = query.Where(u =>
                        (u.PlayerProfile != null && u.PlayerProfile.Age >= filter.MinAge.Value) ||
                        (u.CoachProfile != null && u.CoachProfile.Age >= filter.MinAge.Value)
                    );
                }

                if (filter.MaxAge.HasValue)
                {
                    query = query.Where(u =>
                        (u.PlayerProfile != null && u.PlayerProfile.Age <= filter.MaxAge.Value) ||
                        (u.CoachProfile != null && u.CoachProfile.Age <= filter.MaxAge.Value)
                    );
                }

                // Filter by Position (Applicable to Players only)
                if (!string.IsNullOrWhiteSpace(filter.Position))
                {
                    var positionTerm = filter.Position.ToLower();
                    query = query.Where(u => u.PlayerProfile != null && 
                    u.PlayerProfile.Position != null &&
                    u.PlayerProfile.Position.ToLower().Contains(positionTerm));
                }

                // Filter by Sport Type (THE COMPLEX SCENARIO)
                if (filter.SportTypeId.HasValue)
                {
                    int targetSportId = filter.SportTypeId.Value;

                    // Step A: Subquery to find valid AppUserIds for Clubs that have this sport
                    // This handles the Many-to-Many junction table (ClubSportType)
                    var clubsWithThisSport = _unitOfWork.GetRepository<ClubSportType>().GetQueryable()
                        .Where(cst => cst.SportTypeId == targetSportId)
                        .Select(cst => cst.Club.AppUserId); // Gets the AppUserId tied to the Club

                    // Step B: Apply the filter across ALL user types
                    query = query.Where(u =>
                        // For individuals: Cast Enum to Int
                        (u.PlayerProfile != null && (int)u.PlayerProfile.SportType == targetSportId) ||
                        (u.CoachProfile != null && (int)u.CoachProfile.SportType == targetSportId) ||
                        (u.ScoutProfile != null && (int)u.ScoutProfile.SportType == targetSportId) ||
                        (u.InstituteProfile != null && (int)u.InstituteProfile.SportType == targetSportId) ||
                        // For clubs: Check if their AppUserId is in the subquery list
                        (u.ClubProfile != null && clubsWithThisSport.Contains(u.Id))
                    );
                }

                // 3. --- EXECUTION & PAGINATION ---

                var totalCount = await query.CountAsync();

                var result = await query
                    .OrderBy(u => u.Name.FirstName)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(u => new SearchResultDto
                    {
                        UserId = u.Id,
                        FullName = u.Name != null ? $"{u.Name.FirstName} {u.Name.SecondName}" : "Unknown User",
                        ProfilePictureUrl = u.ProfilePicture,
                        Location = u.Location,
                        Position = u.PlayerProfile != null ? u.PlayerProfile.Position : null,

                        // Dynamically determine UserType for the UI badge based on the loaded navigation properties
                        UserType = u.PlayerProfile != null ? "Player" :
                               u.CoachProfile != null ? "Coach" :
                               u.ClubProfile != null ? "Club" :
                               u.ScoutProfile != null ? "Scout" :
                               u.InstituteProfile != null ? "Institute" : "Other"
                    }).ToListAsync();

                return new PagedResultDto<SearchResultDto>
                {
                    Items = result,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
            catch (Exception)
            {
                return new PagedResultDto<SearchResultDto>();
            }
        }
    }
}
