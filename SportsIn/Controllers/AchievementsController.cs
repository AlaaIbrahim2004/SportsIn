using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsInBLL.DTOs;
using SportsInBLL.DTOs.Achievements;
using SportsInBLL.Interfaces;

namespace SportsInPL.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AchievementsController : ControllerBase
    {
        private readonly IAchievementService _achievementService;

        public AchievementsController(IAchievementService achievementService)
        {
            _achievementService = achievementService;
        }

        private string GetCurrentUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        #region Achievement Management

        [HttpPost]
        [RequestSizeLimit(300_000_000)]
        public async Task<IActionResult> Create([FromForm] AchievementDetailsFormDto model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _achievementService.CreateAchievementAsync(model, GetCurrentUserId());
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }


        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(Guid id)
        {
            var achievement = await _achievementService.GetAchievementByIdAsync(id, User.Identity?.IsAuthenticated == true ? GetCurrentUserId() : null);
            return achievement != null ? Ok(achievement) : NotFound(AuthResponseDto.Failure("Achievement not found."));
        }


        [HttpPut("{id}")]
        [RequestSizeLimit(300_000_000)]
        public async Task<IActionResult> Update(Guid id, [FromForm] AchievementDetailsFormDto model)
        {
            var result = await _achievementService.UpdateAchievementAsync(id, model, GetCurrentUserId());
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _achievementService.DeleteAchievementAsync(id, GetCurrentUserId());
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        #endregion

        #region Retrieval & Search (User Portfolio)

        [HttpGet("user/{userId}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetUserAchievements(
            string userId,
            [FromQuery] string? searchTerm,
            [FromQuery] int page = 1,
            [FromQuery] int size = 10)
        {
            var result = await _achievementService.GetAchievementsAsync(
                userId: userId,
                searchTerm: searchTerm,
                currentUserId: User.Identity?.IsAuthenticated == true ? GetCurrentUserId() : null,
                pageNumber: page,
                pageSize: size);

            return Ok(result);
        }

        #endregion
    }
}