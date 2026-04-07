using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsInBLL.DTOs;
using SportsInBLL.DTOs.Courses;
using SportsInBLL.DTOs.Posts;
using SportsInBLL.Interfaces;

namespace SportsInPL.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PostsController : ControllerBase
    {
        private readonly IPostService _postService;

        public PostsController(IPostService postService)
        {
            _postService = postService;
        }

        // Helper Method: Safely retrieve the user ID from the JWT Token
        private string GetCurrentUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        #region Post Management
        //1
        [HttpPost]
        [RequestSizeLimit(300_000_000)] // 300 MB Limit for video uploads
        public async Task<IActionResult> Create([FromForm] PostDetailsFormDto model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _postService.CreatePostAsync(model, GetCurrentUserId());
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }


        //2
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var post = await _postService.GetPostByIdAsync(id, GetCurrentUserId());
            return post != null ? Ok(post) : NotFound(AuthResponseDto.Failure("Post not found or private."));
        }

        //3
        [HttpPut("{id}")]
        [RequestSizeLimit(300_000_000)]
        public async Task<IActionResult> Update(Guid id, [FromForm] PostDetailsFormDto model)
        {
            var result = await _postService.UpdatePostAsync(id, model, GetCurrentUserId());
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        //4
        // Soft Delete Post
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _postService.DeletePostAsync(id, GetCurrentUserId());
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }


        //5
        // (Activate/Deactivate)
        [HttpPatch("{id}/toggle-visibility")]
        public async Task<IActionResult> ToggleVisibility(Guid id)
        {
            var result = await _postService.TogglePostActiveAsync(id, GetCurrentUserId());
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        #endregion

        #region Feed, Profile & Search (The Unified Engine)


        //6
        // Home Feed & Search & Filter by SportType (Ordered by latest)
        [HttpGet("feed")]
        [AllowAnonymous] // Allow Visitors
        public async Task<IActionResult> GetFeed(
             [FromQuery] string? targetUserId,
             [FromQuery] string? searchTerm,
             [FromQuery] int? sportTypeId,
             [FromQuery] bool onlyInactive = false,
             [FromQuery] int page = 1,
             [FromQuery] int size = 10)
        {
            var result = await _postService.GetDiscoveryFeedAsync(
                currentUserId: User.Identity?.IsAuthenticated == true ? GetCurrentUserId() : "",
                targetUserId: targetUserId,
                fetchOnlyInactive: onlyInactive,
                searchTerm: searchTerm,
                sportTypeId: sportTypeId,
                pageNumber: page,
                pageSize: size);

            return Ok(result);
        }

        #endregion

        #region Interactions (Likes & Comments)

        //7
        // Toggle Like
        [HttpPost("{id}/like")]
        public async Task<IActionResult> ToggleLike(Guid id)
        {
            var result = await _postService.ToggleLikeAsync(id, GetCurrentUserId());
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }


        //8
        [HttpPost("{id}/comment")]
        public async Task<IActionResult> AddComment(Guid id, [FromBody] string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return BadRequest("Text is required.");
            var result = await _postService.AddCommentAsync(id, GetCurrentUserId(), text);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }


        //9
        [AllowAnonymous]
        [HttpGet("{id}/likes")]
        public async Task<IActionResult> GetLikes(Guid id, [FromQuery] int page = 1, [FromQuery] int size = 20)
        {
            var result = await _postService.GetPostLikesPagedAsync(id, page, size);
            return Ok(result);
        }


        //10
        [AllowAnonymous]
        [HttpGet("{id}/comments")]
        public async Task<IActionResult> GetComments(Guid id, [FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            var result = await _postService.GetPostCommentsPagedAsync(id, page, size);
            return Ok(result);
        }

        #endregion



        #region Comment Management (Updates & Deletion)

        //11
        // Owner only
        [HttpPut("comments/{commentId}")]
        public async Task<IActionResult> UpdateComment(Guid commentId, [FromBody] CommentFormDto model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _postService.UpdateCommentAsync(commentId, GetCurrentUserId(), model);

            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }


        //12
        // Owner only
        [HttpDelete("comments/{commentId}")]
        public async Task<IActionResult> DeleteComment(Guid commentId)
        {
            var result = await _postService.DeleteCommentAsync(commentId, GetCurrentUserId());

            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }


        [HttpPost("{id}/progress")]
        public async Task<IActionResult> UpdateProgress(Guid id, [FromBody] ProgressUpdateDto dto)
        {
            var result = await _postService.UpdatePostProgressAsync(id, dto, GetCurrentUserId());
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }
        #endregion

    }
}