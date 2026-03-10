using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsInBLL.DTOs;
using SportsInBLL.DTOs.Advertisements;
using SportsInBLL.DTOs.Courses;
using SportsInBLL.DTOs.Posts;
using SportsInBLL.Interfaces;

namespace SportsInPL.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AdvertisementsController : ControllerBase
    {
        private readonly IAdvertisementService _adService;

        public AdvertisementsController(IAdvertisementService adService)
        {
            _adService = adService;
        }

        private string GetCurrentUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        #region Ad Management (Advertisers Only)

        [HttpPost]
        [RequestSizeLimit(500_000_000)]
        public async Task<IActionResult> CreateAd([FromForm] AdFormDto model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _adService.CreateAdAsync(model, GetCurrentUserId());
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPut("{id}")]
        [RequestSizeLimit(500_000_000)]
        public async Task<IActionResult> UpdateAd(Guid id, [FromForm] AdFormDto model)
        {
            var result = await _adService.UpdateAdAsync(id, model, GetCurrentUserId());
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAd(Guid id)
        {
            var result = await _adService.DeleteAdAsync(id, GetCurrentUserId());
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPost("{id}/toggle-status")]
        public async Task<IActionResult> ToggleStatus(Guid id)
        {
            var result = await _adService.ToggleAdStatusAsync(id, GetCurrentUserId());
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }


        [HttpGet("user-ads")]
        public async Task<IActionResult> GetUserAds(
            [FromQuery] string? userId,
            [FromQuery] bool? isActive,
            [FromQuery] string? searchTerm,
            [FromQuery] int? sportTypeId,
            [FromQuery] int page = 1,
            [FromQuery] int size = 10)
        {
            var targetId = userId ?? GetCurrentUserId();
            var result = await _adService.GetUserAdsAsync(targetId, isActive, searchTerm, sportTypeId, page, size);
            return Ok(result);
        }


        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard([FromQuery] Guid? adId)
        {
            var result = await _adService.GetAdvertiserDashboardAsync(GetCurrentUserId(), adId);
            return Ok(result);
        }

        #endregion

        #region Discovery & Engagement (All Users)

        [HttpGet("feed")]
        public async Task<IActionResult> GetDiscoveryFeed([FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            var result = await _adService.GetDiscoveryFeedAsync(GetCurrentUserId(), page, size);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAdDetails(Guid id)
        {
            var ad = await _adService.GetAdByIdAsync(id, GetCurrentUserId());
            return ad != null ? Ok(ad) : NotFound(AuthResponseDto.Failure("Ad not found."));
        }

        [HttpPost("{id}/click")]
        public async Task<IActionResult> LogClick(Guid id)
        {
            await _adService.IncrementAdClickCountAsync(id, GetCurrentUserId());
            return Ok(AuthResponseDto.Success("Click logged."));
        }

        #endregion

        #region Likes & Comments

        [HttpPost("{id}/like")]
        public async Task<IActionResult> ToggleLike(Guid id)
        {
            var result = await _adService.ToggleLikeAsync(id, GetCurrentUserId());
            return Ok(result);
        }

        [HttpGet("{id}/likers")]
        public async Task<IActionResult> GetAdLikers(Guid id, [FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            var result = await _adService.GetAdLikesPagedAsync(id, page, size);
            return Ok(result);
        }

        [HttpPost("{id}/comments")]
        public async Task<IActionResult> AddComment(Guid id, [FromBody] string text)
        {
            var result = await _adService.AddCommentAsync(id, GetCurrentUserId(), text);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPut("comments/{commentId}")]
        public async Task<IActionResult> UpdateComment(Guid commentId, [FromBody] CommentFormDto model)
        {
            var result = await _adService.UpdateCommentAsync(commentId, GetCurrentUserId(), model);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("comments/{commentId}")]
        public async Task<IActionResult> DeleteComment(Guid commentId)
        {
            var result = await _adService.DeleteCommentAsync(commentId, GetCurrentUserId());
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("{id}/comments")]
        public async Task<IActionResult> GetComments(Guid id, [FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            var result = await _adService.GetAdCommentsPagedAsync(id, page, size);
            return Ok(result);
        }

        #endregion

        #region Video Progress

        [HttpPost("{id}/progress")]
        public async Task<IActionResult> UpdateProgress(Guid id, [FromBody] ProgressUpdateDto dto)
        {
            var result = await _adService.UpdateAdProgressAsync(id, dto, GetCurrentUserId());
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        #endregion
    }
}