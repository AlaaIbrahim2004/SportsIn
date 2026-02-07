using SportsInBLL.DTOs;
using SportsInBLL.DTOs.Profile_DTOs;
using System.Threading.Tasks;

namespace SportsInBLL.Interfaces
{
    /// <summary>
    /// Interface for Profile-related operations.
    /// Supports retrieving unified profile data for all user roles.
    /// </summary>
    public interface IProfileService
    {
        Task<UserProfileDto?> GetProfileAsync(string targetUserId, string currentUserId);
        /// <summary>
        /// Updates the current user's profile data based on their role.
        /// Returns true if the update was successful.
        /// </summary>
        Task<bool> UpdateProfileAsync(string userId, UserProfileDto model);
    }
}