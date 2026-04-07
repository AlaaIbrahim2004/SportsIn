using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsInBLL.DTOs.Profile_DTOs;
using SportsInBLL.Interfaces;
using System.Security.Claims;

namespace SportsInPL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly IProfileService _profileService;

        public ProfileController(IProfileService profileService)
        {
            _profileService = profileService;
        }

        /// <summary>
        /// Retrieves the profile of a specific user.
        /// Includes social status relative to the current logged-in user.
        /// </summary>
        /// <param name="userId">The ID of the target user.</param>
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetProfile(string userId)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId)) return Unauthorized();

            var profile = await _profileService.GetProfileAsync(userId, currentUserId);

            if (profile == null)
                return NotFound(new { message = "User profile not found." });

            return Ok(profile);
        }

        [HttpPut("Update")]
        public async Task<IActionResult> UpdateProfile([FromForm] UserProfileDto model)
        {

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            var success = await _profileService.UpdateProfileAsync(userId, model);

            if (success)
            {
                return Ok(new { message = "Profile updated successfully." });
            }

            return BadRequest(new { message = "Failed to update profile. Please check your data or role." });
        }

        #region Recommendation
        [HttpGet("feed")]
        [Authorize]
        public async Task<ActionResult<List<UserProfileDto>>> GetProfileFeed([FromQuery] int count = 10)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized(new { Message = "User not found." });


            var profiles = await _profileService.GetRecommendedProfilesFeedAsync(currentUserId, "profile", count);

            return Ok(profiles);
        }
        #endregion
    }
}
