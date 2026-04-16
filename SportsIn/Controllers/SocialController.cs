using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsInBLL.DTOs;
using SportsInBLL.DTOs.Profile_DTOs;
using SportsInBLL.Interfaces;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SportsInPL.Controllers
{
    /// <summary>
    /// Controller for handling user-to-user social interactions (Follows and Connections).
    /// All endpoints are protected by JWT Authentication.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SocialController : ControllerBase
    {
        private readonly ISocialService _socialService;

        public SocialController(ISocialService socialService)
        {
            _socialService = socialService;
        }

        /// <summary>
        /// Toggles follow/unfollow for a target user.
        /// If following exists, it removes it; otherwise, it creates it.
        /// </summary>
        [HttpPost("follow/{targetId}")]
        public async Task<IActionResult> ToggleFollow(string targetId)
        {
            // Extract the current logged-in user's ID from the JWT Claims
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId)) return Unauthorized();

            var success = await _socialService.ToggleFollowAsync(currentUserId, targetId);

            return success
                ? Ok(new { message = "Follow action performed successfully." })
                : BadRequest(new { message = "Failed to toggle follow. Ensure you aren't following yourself or user exists." });
        }

        /// <summary>
        /// Sends a connection request to another user.
        /// Receives TargetUserId (ReceiverId) in the request body.
        /// </summary>
        [HttpPost("connect")]
        public async Task<IActionResult> RequestConnection([FromBody] ConnectionRequestDto model)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var success = await _socialService.SendConnectionRequestAsync(currentUserId!, model.ReceiverId);

            return success
                ? Ok(new { message = "Connection request sent successfully." })
                : BadRequest(new { message = "Unable to send connection request. One might already exist." });
        }

        /// <summary>
        /// Responds to a pending connection request (Accept or Reject).
        /// Action is performed by the receiver of the request.
        /// </summary>
        [HttpPut("respond-connection")]
        public async Task<IActionResult> RespondToConnection([FromBody] ConnectionResponseDto model)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var success = await _socialService.RespondToConnectionRequestAsync(currentUserId!, model.SenderId, model.Status);

            return success
                ? Ok(new { message = $"Connection request {model.Status}." })
                : BadRequest(new { message = "Invalid response or request no longer exists." });
        }

        /// <summary>
        /// Removes an existing connection (Un-connect) between two users.
        /// </summary>
        [HttpDelete("connect/{targetId}")]
        public async Task<IActionResult> RemoveConnection(string targetId)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var success = await _socialService.RemoveConnectionAsync(currentUserId!, targetId);

            return success
                ? Ok(new { message = "Connection removed successfully." })
                : BadRequest(new { message = "Failed to remove connection." });
        }

        [HttpGet("connection-requests")]
        public async Task<IActionResult> GetConnectionRequests(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10
            )
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var requests = await _socialService.GetAllConnectionsRequestsAsync(currentUserId!, pageNumber, pageSize);

            return Ok(requests);
        }


        [HttpGet("{userId}/followers")]
        public async Task<IActionResult> GetFollowers(string userId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId)) return Unauthorized();

            var result = await _socialService.GetFollowersAsync(userId, currentUserId, pageNumber, pageSize);
            return Ok(result);
        }

        [HttpGet("{userId}/following")]
        public async Task<IActionResult> GetFollowing(string userId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId)) return Unauthorized();

            var result = await _socialService.GetFollowingAsync(userId, currentUserId, pageNumber, pageSize);
            return Ok(result);
        }

        [HttpGet("{userId}/connections")]
        public async Task<IActionResult> GetConnections(string userId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId)) return Unauthorized();

            var result = await _socialService.GetConnectionsAsync(userId, currentUserId, pageNumber, pageSize);
            return Ok(result);
        }
    }
}
    