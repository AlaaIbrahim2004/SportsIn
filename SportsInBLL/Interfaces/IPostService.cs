using SportsInBLL.DTOs;
using SportsInBLL.DTOs.Courses;
using SportsInBLL.DTOs.Posts;
using SportsInBLL.DTOs.Shared;

namespace SportsInBLL.Interfaces
{
    public interface IPostService
    {
        Task<AuthResponseDto> CreatePostAsync(PostDetailsFormDto model, string userId);

        Task<PostResponseDto?> GetPostByIdAsync(Guid postId, string userId);

        /* The Unified Feed Engine: Handles Discovery, Profile View, Search, all feed 
           and Private Inactive posts for owners.
        */
        Task<PagedResultDto<PostResponseDto>> GetDiscoveryFeedAsync(
            string currentUserId,
            string? targetUserId = null,
            bool fetchOnlyInactive = false,
            string? searchTerm = null,
            int? sportTypeId = null,
            int pageNumber = 1,
            int pageSize = 10);

        /* Update post details (Only by Owner) */
        Task<AuthResponseDto> UpdatePostAsync(Guid postId, PostDetailsFormDto model, string userId);

        /* Soft delete post and its interactions (Only by Owner) */
        Task<AuthResponseDto> DeletePostAsync(Guid postId, string userId);

        /* Toggle post visibility between Active and Inactive (Only by Owner) */
        Task<AuthResponseDto> TogglePostActiveAsync(Guid postId, string userId);


        // --- Interactions (Likes & Comments) ---

        Task<AuthResponseDto> ToggleLikeAsync(Guid postId, string userId);

        Task<AuthResponseDto> AddCommentAsync(Guid postId, string userId, string text);

        Task<PagedResultDto<LikerResponseDto>> GetPostLikesPagedAsync(Guid postId, int pageNumber, int pageSize);

        Task<PagedResultDto<CommentResponseDto>> GetPostCommentsPagedAsync(Guid postId, int pageNumber, int pageSize);


        // --- Comment Management ---

        /* Edit an existing comment (Only by Author) */
        Task<AuthResponseDto> UpdateCommentAsync(Guid commentId, string userId, CommentFormDto model);

        /* Soft delete a comment (Only by Author) */
        Task<AuthResponseDto> DeleteCommentAsync(Guid commentId, string userId);


        Task<AuthResponseDto> UpdatePostProgressAsync(Guid postId, ProgressUpdateDto dto, string userId);
    }
}