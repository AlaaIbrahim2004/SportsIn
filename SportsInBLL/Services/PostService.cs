using SportsInBLL.DTOs;
using SportsInBLL.DTOs.Posts;
using SportsInBLL.Interfaces;
using SportsInDAL.Data.Entities;
using SportsInDAL.Data.Entities.Enums;
using SportsInDAL.Repositories;


namespace SportsInBLL.Services
{
    public class PostService : IPostService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICloudinaryService _cloudinary;

        public PostService(IUnitOfWork unitOfWork, ICloudinaryService cloudinary)
        {
            _unitOfWork = unitOfWork;
            _cloudinary = cloudinary;
        }

        public async Task<AuthResponseDto> CreatePostAsync(PostCreateDto model, string userId)
        {
            string mediaUrl = null;

            if (model.MediaFile != null)
            {
                if (model.MediaFile.ContentType.Contains("image"))
                    mediaUrl = await _cloudinary.UploadImageAsync(model.MediaFile);
                else if (model.MediaFile.ContentType.Contains("video"))
                    mediaUrl = await _cloudinary.UploadVideoAsync(model.MediaFile);
            }

            var post = new Post
            {
                Title = model.Title,
                Description = model.Description,
                MediaUrl = mediaUrl,
                AppUserId = userId,
                SportType = model.SportType
            };

            await _unitOfWork.Posts.AddAsync(post);
            await _unitOfWork.CompleteAsync();

            var log = new ActivityLog
            {
                AppUserId = userId,
                ActionType = ActivityAction.Create,
                EntityType = ActivityEntity.Post,
                EntityId = post.Id
            };
            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(log);

            var result = await _unitOfWork.CompleteAsync();

            return result > 0
                ? AuthResponseDto.Success("Post created successfully!")
                : AuthResponseDto.Failure("Failed to create post.");
        }

        public async Task<PostResponseDto?> GetPostByIdAsync(int postId, string userId)
        {
            // Retrieve the detailed post from the repository
            var post = await _unitOfWork.Posts.GetPostByIdAsync(postId);

            if (post == null) return null;

            // Optional: Log that the user viewed this specific post
            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                AppUserId = userId,
                ActionType = ActivityAction.View,
                EntityType = ActivityEntity.Post,
                EntityId = postId
            });

            await _unitOfWork.CompleteAsync();

            return MapToResponseDto(post, userId);
        }

        public async Task<IEnumerable<PostResponseDto>> GetAllPostsAsync(string currentUserId)
        {
            var posts = await _unitOfWork.Posts.GetHomeFeedAsync();
            return posts.Select(p => MapToResponseDto(p, currentUserId));
        }

        public async Task<AuthResponseDto> UpdatePostAsync(int postId, PostUpdateDto model, string userId)
        {
            var post = await _unitOfWork.Posts.GetByIdAsync(postId);

            if (post == null || post.AppUserId != userId)
                return AuthResponseDto.Failure("Unauthorized or Post not found.");

            post.Title = model.Title;
            post.Description = model.Description;
            post.UpdatedAt = DateTime.UtcNow;

            if (model.MediaFile != null)
                post.MediaUrl = await _cloudinary.UploadImageAsync(model.MediaFile);

            _unitOfWork.Posts.Update(post);

            var log = new ActivityLog
            {
                AppUserId = userId,
                ActionType = ActivityAction.Edit, // Enum
                EntityType = ActivityEntity.Post,
                EntityId = postId
            };
            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(log);

            await _unitOfWork.CompleteAsync();

            return AuthResponseDto.Success("Post updated successfully.");
        }






        public async Task<AuthResponseDto> DeletePostAsync(int postId, string userId)
        {
            var post = await _unitOfWork.Posts.GetByIdAsync(postId);

            if (post == null || post.AppUserId != userId)
                return AuthResponseDto.Failure("Unauthorized.");

            post.IsDeleted = true;
            post.DeletedAt = DateTime.UtcNow;


            var log = new ActivityLog
            {
                AppUserId = userId,
                ActionType = ActivityAction.Delete,
                EntityType = ActivityEntity.Post,
                EntityId = postId
            };
            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(log);

            await _unitOfWork.CompleteAsync();
            return AuthResponseDto.Success("Post deleted.");
        }

        public async Task<IEnumerable<PostResponseDto>> SearchAsync(string? term, int? sportId, string userId)
        {

            if (!string.IsNullOrEmpty(term))
            {
                var log = new ActivityLog
                {
                    AppUserId = userId,
                    ActionType = ActivityAction.Search,
                    EntityType = ActivityEntity.Post,
                    EntityId = 0, // في البحث لا يوجد كيان محدد، لذا نضع 0
                    AdditionalInfo = term
                };
                await _unitOfWork.GetRepository<ActivityLog>().AddAsync(log);
                await _unitOfWork.CompleteAsync();
            }

            var posts = await _unitOfWork.Posts.SearchPostsAsync(term, sportId);
            return posts.Select(p => MapToResponseDto(p, userId));
        }

        public async Task<IEnumerable<LikerResponseDto>> GetLikesAsync(int postId)
        {
            var likes = await _unitOfWork.Posts.GetPostLikesAsync(postId);
            return likes.Select(l => new LikerResponseDto
            {
                UserId = l.AppUserId,
                Name = $"{l.AppUser?.Name?.FirstName} {l.AppUser?.Name?.SecondName}",
                ProfilePicture = l.AppUser?.ProfilePicture,
                LikedAt = l.CreatedAt
            });
        }

        public async Task<IEnumerable<CommentResponseDto>> GetCommentsAsync(int postId)
        {
            var comments = await _unitOfWork.Posts.GetPostCommentsAsync(postId);
            return comments.Select(c => new CommentResponseDto
            {
                CommentId = c.Id,
                Text = c.Text, // تأكدي إن الخاصية اسمها Text في الـ Entity والـ DTO
                Name = $"{c.AppUser?.Name?.FirstName} {c.AppUser?.Name?.SecondName}",
                Picture = c.AppUser?.ProfilePicture,
                CreatedAt = c.CreatedAt
            });
        }

        // Toggle Like: If the user liked it, remove it. If not, add it.
        public async Task<AuthResponseDto> ToggleLikeAsync(int postId, string userId)
        {
            // Check if the user already liked this post
            var existingLike = await _unitOfWork.Posts.GetLikeAsync(postId, userId);

            if (existingLike != null)
            {
                existingLike.DeletedAt = DateTime.UtcNow;
                _unitOfWork.Posts.RemoveLike(existingLike);

                // AI Tracking: Log the UNLIKE action as a negative signal
                await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
                {
                    AppUserId = userId,
                    ActionType = ActivityAction.Unlike, // Ensure 'Unlike' is in your ActivityAction Enum
                    EntityType = ActivityEntity.Post,
                    EntityId = postId
                });

                await _unitOfWork.CompleteAsync();
                return AuthResponseDto.Success("Like removed successfully!");
            }

            var like = new PostLike { PostId = postId, AppUserId = userId };
            await _unitOfWork.Posts.AddLikeAsync(like);

            // Track this interaction for the recommendation engine
            var log = new ActivityLog
            {
                AppUserId = userId,
                ActionType = ActivityAction.Like,
                EntityType = ActivityEntity.Post,
                EntityId = postId
            };
            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(log);

            await _unitOfWork.CompleteAsync();
            return AuthResponseDto.Success("Post liked successfully!");
        }

        // Add Comment: Store the user's feedback and log the activity
        public async Task<AuthResponseDto> AddCommentAsync(int postId, string userId, string text)
        {
            var comment = new PostComment
            {
                PostId = postId,
                AppUserId = userId,
                Text = text
            };

            await _unitOfWork.Posts.AddCommentAsync(comment);

            // Log the comment action
            var log = new ActivityLog
            {
                AppUserId = userId,
                ActionType = ActivityAction.Comment,
                EntityType = ActivityEntity.Post,
                EntityId = postId,
                AdditionalInfo = text
            };
            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(log);

            await _unitOfWork.CompleteAsync();
            return AuthResponseDto.Success("Comment added successfully.");
        }

        public async Task<AuthResponseDto> UpdateCommentAsync(int commentId, string userId, CommentUpdateDto model)
        {
            var comment = await _unitOfWork.Posts.GetCommentByIdAsync(commentId);

            // Security check: Only the author can edit the comment
            if (comment == null || comment.AppUserId != userId)
                return AuthResponseDto.Failure("Unauthorized or comment not found.");

            comment.Text = model.Text;
            comment.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Posts.UpdateComment(comment);

            // AI Tracking: Log the edit with context (PostId + New Text)
            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                AppUserId = userId,
                ActionType = ActivityAction.Edit,
                EntityType = ActivityEntity.Comment,
                EntityId = commentId,
                ParentEntityId = comment.PostId, // Now PostId is a clean Integer column
                AdditionalInfo = model.Text // Storing the text for sentiment analysis
            });

            await _unitOfWork.CompleteAsync();
            return AuthResponseDto.Success("Comment updated.");
        }

        public async Task<AuthResponseDto> DeleteCommentAsync(int commentId, string userId)
        {
            var comment = await _unitOfWork.Posts.GetCommentByIdAsync(commentId);

            if (comment == null || comment.AppUserId != userId)
                return AuthResponseDto.Failure("Unauthorized.");

            comment.DeletedAt = DateTime.UtcNow;
            _unitOfWork.Posts.DeleteComment(comment);

            // Log the deletion
            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                AppUserId = userId,
                ActionType = ActivityAction.Delete,
                EntityType = ActivityEntity.Comment,
                EntityId = commentId,
                ParentEntityId = comment.PostId // Now PostId is a clean Integer column
            });

            await _unitOfWork.CompleteAsync();
            return AuthResponseDto.Success("Comment deleted.");
        }

        // 6. Private mapping helper to convert Entity to Response DTO
        private PostResponseDto MapToResponseDto(Post post, string currentUserId)
        {
            return new PostResponseDto
            {
                Id = post.Id,
                Title = post.Title,
                Description = post.Description,
                MediaUrl = post.MediaUrl,
                CreatedAt = post.CreatedAt,

                // Fix 1: Use FirstName and SecondName (Property .Full does not exist)
                AuthorName = post.AppUser?.Name != null
                    ? $"{post.AppUser.Name.FirstName} {post.AppUser.Name.SecondName}"
                    : "Unknown Athlete",
                AuthorPicture = post.AppUser?.ProfilePicture,

                LikesCount = post.Likes?.Count ?? 0,
                CommentsCount = post.Comments?.Count(c => !c.IsDeleted) ?? 0,
                IsLikedByCurrentUser = post.Likes?.Any(l => l.AppUserId == currentUserId) ?? false,

                // Fix 2: Mapping Top Likers (Ensuring property names match UserSummaryDto)
                TopLikers = post.Likes?
                    .Take(3)
                    .Select(l => new UserSummaryDto
                    {
                        UserId = l.AppUserId,
                        FullName = l.AppUser?.Name != null
                            ? $"{l.AppUser.Name.FirstName} {l.AppUser.Name.SecondName}"
                            : "User",
                        // Make sure UserSummaryDto has 'ProfilePicture' property
                        ProfilePictureUrl = l.AppUser?.ProfilePicture
                    }).ToList() ?? new(),

                // Fix 3: Mapping Top Comments (Matches your PostCommentResponseDto structure)
                TopComments = post.Comments?
                    .Where(c => !c.IsDeleted)
                    .OrderByDescending(c => c.CreatedAt)
                    .Take(3)
                    .Select(c => new PostCommentResponseDto
                    {
                        CommentId = c.Id,
                        Text = c.Text, // Verify if your entity property is 'Text' or 'Content'
                        Name = c.AppUser?.Name != null
                            ? $"{c.AppUser.Name.FirstName} {c.AppUser.Name.SecondName}"
                            : "User",
                        Picture = c.AppUser?.ProfilePicture,
                        CreatedAt = c.CreatedAt
                    }).ToList() ?? new()
            };
        }

    }

}
