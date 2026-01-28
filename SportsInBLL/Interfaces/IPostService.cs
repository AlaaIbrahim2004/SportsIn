using SportsInBLL.DTOs;
using SportsInBLL.DTOs.Posts;

namespace SportsInBLL.Interfaces
{
    public interface IPostService
    {
        Task<AuthResponseDto> CreatePostAsync(PostCreateDto model, string userId);
        Task<PostResponseDto?> GetPostByIdAsync(int postId, string userId);
        Task<IEnumerable<PostResponseDto>> GetAllPostsAsync(string currentUserId);
        Task<AuthResponseDto> UpdatePostAsync(int postId, PostUpdateDto model, string userId);
        Task<AuthResponseDto> DeletePostAsync(int postId, string userId);
        Task<IEnumerable<PostResponseDto>> SearchAsync(string? term, int? sportId, string userId);


        // Interactions
        Task<AuthResponseDto> ToggleLikeAsync(int postId, string userId);
        Task<AuthResponseDto> AddCommentAsync(int postId, string userId, string text);
        Task<IEnumerable<LikerResponseDto>> GetLikesAsync(int postId);
        Task<IEnumerable<CommentResponseDto>> GetCommentsAsync(int postId);

        // Comment Management
        Task<AuthResponseDto> UpdateCommentAsync(int commentId, string userId, CommentUpdateDto model);
        Task<AuthResponseDto> DeleteCommentAsync(int commentId, string userId);
    }
}
