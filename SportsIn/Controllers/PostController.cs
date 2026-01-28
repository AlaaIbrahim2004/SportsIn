using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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

        // 1. Create Post (Multipart for Image/Video uploads)
        [HttpPost]
        [RequestSizeLimit(100_000_000)] // 100MB Limit for video uploads
        //[RequestSizeLimit(100_000_000)]
        public async Task<IActionResult> Create([FromForm] PostCreateDto model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _postService.CreatePostAsync(model, GetCurrentUserId());
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        // 2. Get Post by ID (Includes TopLikers and TopComments)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var post = await _postService.GetPostByIdAsync(id, GetCurrentUserId());
            return post != null ? Ok(post) : NotFound("Post not found.");
        }

        // 3. Update Post
        [HttpPut("{id}")]
        [RequestSizeLimit(100_000_000)]
        //[RequestSizeLimit(100_000_000)]
        public async Task<IActionResult> Update(int id, [FromForm] PostUpdateDto model)
        {
            var result = await _postService.UpdatePostAsync(id, model, GetCurrentUserId());
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        // 4. Soft Delete Post
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _postService.DeletePostAsync(id, GetCurrentUserId());
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        // 5. Home Feed (Ordered by latest)
        [HttpGet("feed")]
        public async Task<IActionResult> GetFeed()
        {
            var posts = await _postService.GetAllPostsAsync(GetCurrentUserId());
            return Ok(posts);
        }

        // 6. Search & Filter by SportType Enum
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? term, [FromQuery] int? sportTypeId)
        {
            var results = await _postService.SearchAsync(term, sportTypeId, GetCurrentUserId());
            return Ok(results);
        }

        #endregion

        #region Interactions (Likes & Comments)

        // 7. Toggle Like (Add or Remove)
        [HttpPost("{id}/like")]
        public async Task<IActionResult> ToggleLike(int id)
        {
            var result = await _postService.ToggleLikeAsync(id, GetCurrentUserId());
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        // 8. Add New Comment
        [HttpPost("{id}/comment")]
        public async Task<IActionResult> AddComment(int id, [FromBody] CommentCreateDto model)
        {
            if (string.IsNullOrWhiteSpace(model.Text))
                return BadRequest("Comment text cannot be empty.");

            var result = await _postService.AddCommentAsync(id, GetCurrentUserId(), model.Text);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        // 9. Update Existing Comment (Missing Addition)
        [HttpPut("comments/{commentId}")]
        public async Task<IActionResult> UpdateComment(int commentId, [FromBody] CommentUpdateDto model)
        {
            var result = await _postService.UpdateCommentAsync(commentId, GetCurrentUserId(), model);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        // 10. Delete Comment (Missing Addition)
        [HttpDelete("comments/{commentId}")]
        public async Task<IActionResult> DeleteComment(int commentId)
        {
            var result = await _postService.DeleteCommentAsync(commentId, GetCurrentUserId());
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        // 11. Get All Likes for UI Modal
        [HttpGet("{id}/likes")]
        public async Task<IActionResult> GetLikes(int id)
        {
            var likes = await _postService.GetLikesAsync(id);
            return Ok(likes);
        }

        // 12. Get All Comments for UI Feed
        [HttpGet("{id}/comments")]
        public async Task<IActionResult> GetComments(int id)
        {
            var comments = await _postService.GetCommentsAsync(id);
            return Ok(comments);
        }

        #endregion
    }
}