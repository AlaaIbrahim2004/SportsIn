using Microsoft.EntityFrameworkCore;
using SportsInDAL.Data.DBContexts;
using SportsInDAL.Data.Entities;
using SportsInDAL.Data.Entities.Enums;
using SportsInDAL.Repositories.Implementations;

namespace SportsInDAL.Repositories
{
    public class PostRepository : GenericRepository<Post>, IPostRepository
    {
        private readonly ApplicationDBContext _context;

        public PostRepository(ApplicationDBContext context) : base(context)
        {
            _context = context;
        }

        // Retrieves a single post with all related navigation properties
        public async Task<Post?> GetPostByIdAsync(int postId)
        {
            return await _context.Posts
                .Include(p => p.AppUser)
                .Include(p => p.Likes)
                .Include(p => p.Comments.Where(c => !c.IsDeleted)) // Filter deleted comments
                    .ThenInclude(c => c.AppUser) // Loading comment authors
                .FirstOrDefaultAsync(p => p.Id == postId && !p.IsDeleted);
        }

        // Fetches the main feed posts ordered by the most recent ones
        public async Task<IEnumerable<Post>> GetHomeFeedAsync()
        {
            return await _context.Posts
                .Include(p => p.AppUser)
                .Include(p => p.Likes)
                .Include(p => p.Comments.Where(c => !c.IsDeleted)) // Filter deleted comments)
                    .ThenInclude(c => c.AppUser)
                .Where(p => !p.IsDeleted)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        // Searches posts based on text matching and specific sport categories
        public async Task<IEnumerable<Post>> SearchPostsAsync(string? searchTerm, int? sportTypeId)
        {
            var query = _context.Posts
           .Include(p => p.AppUser)
           .Include(p => p.Likes)
           .Include(p => p.Comments.Where(c => !c.IsDeleted)) // Filter deleted comments)
           .Where(p => !p.IsDeleted) // Moved here for performance
           .AsQueryable();

            // Text Search Logic
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim().ToLower();
                query = query.Where(p => p.Title.ToLower().Contains(searchTerm) ||
                                       p.Description.ToLower().Contains(searchTerm));
            }

            // Sport Type Filtering Logic 
            if (sportTypeId.HasValue && sportTypeId > 0)
            {
                // Casting the int to your specific Enum type
                var sportEnum = (SportType)sportTypeId.Value;
                query = query.Where(p => p.SportType == sportEnum);
            }

            return await query
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        // 1. Get likes for a specific post
        public async Task<IEnumerable<PostLike>> GetPostLikesAsync(int postId)
        {
            return await _context.PostLikes
                .Where(l => l.PostId == postId)
                .Include(l => l.AppUser)
                .ToListAsync();
        }

        // 2. Get comments for a specific post
        public async Task<IEnumerable<PostComment>> GetPostCommentsAsync(int postId)
        {
            return await _context.PostComments
                .Where(c => c.PostId == postId && !c.IsDeleted)
                .Include(c => c.AppUser)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        // Interaction and Comment persistence logic
        public async Task<PostLike?> GetLikeAsync(int postId, string userId) =>
            await _context.PostLikes.FirstOrDefaultAsync(l => l.PostId == postId && l.AppUserId == userId);

        public async Task AddLikeAsync(PostLike like) => await _context.PostLikes.AddAsync(like);

        public void RemoveLike(PostLike like) => _context.PostLikes.Remove(like);

        public async Task AddCommentAsync(PostComment comment) => await _context.PostComments.AddAsync(comment);

        public async Task<PostComment?> GetCommentByIdAsync(int commentId) =>
            await _context.PostComments.Include(c => c.AppUser).FirstOrDefaultAsync(c => c.Id == commentId);

        public void UpdateComment(PostComment comment) => _context.PostComments.Update(comment);

        public void DeleteComment(PostComment comment) => _context.PostComments.Remove(comment);
    }
}