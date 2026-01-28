using SportsInDAL.Data.Entities;
using SportsInDAL.Repositories.Interfaces;

namespace SportsInDAL.Repositories
{
    public interface IPostRepository : IGenericRepository<Post>
    {
        // Retrieves a single post entity by its unique identifier
        Task<Post?> GetPostByIdAsync(int postId);

        // Fetches a collection of post entities for the home feed
        Task<IEnumerable<Post>> GetHomeFeedAsync();

        // Performs a filtered search on post entities based on keywords and sport types
        Task<IEnumerable<Post>> SearchPostsAsync(string? searchTerm, int? sportTypeId);

        // Gets all like entities associated with a specific post
        Task<IEnumerable<PostLike>> GetPostLikesAsync(int postId);

        // Gets all comment entities associated with a specific post
        Task<IEnumerable<PostComment>> GetPostCommentsAsync(int postId);

        // Social interaction contracts
        Task<PostLike?> GetLikeAsync(int postId, string userId);
        Task AddLikeAsync(PostLike like);
        void RemoveLike(PostLike like);
        Task AddCommentAsync(PostComment comment);

        // Comment management contracts
        Task<PostComment?> GetCommentByIdAsync(int commentId);
        void UpdateComment(PostComment comment);
        void DeleteComment(PostComment comment);
    }
}

