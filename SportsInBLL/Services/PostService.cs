using Microsoft.EntityFrameworkCore;
using SportsInBLL.DTOs;
using SportsInBLL.DTOs.Courses;
using SportsInBLL.DTOs.Posts;
using SportsInBLL.DTOs.Shared;
using SportsInBLL.Interfaces;
using SportsInDAL.Data.Entities;
using SportsInDAL.Data.Entities.Enums;
using SportsInDAL.Data.Entities.Enums.Notifications;
using SportsInDAL.Data.Entities.Posts;
using SportsInDAL.Repositories;


namespace SportsInBLL.Services
{
    public class PostService : IPostService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICloudinaryService _cloudinary;
        private readonly INotificationService _notificationService;

        public PostService(IUnitOfWork unitOfWork, ICloudinaryService cloudinary,INotificationService notificationService)
        {
            _unitOfWork = unitOfWork;
            _cloudinary = cloudinary;
            _notificationService = notificationService;
        }

        public async Task<AuthResponseDto> CreatePostAsync(PostDetailsFormDto model, string userId)
        {
            var sportExists = await _unitOfWork.GetRepository<SportTypeEntity>()
                .GetQueryable()
                .AnyAsync(s => s.Id == model.SportTypeId);

            if (!sportExists)
                return AuthResponseDto.Failure("Invalid Sport Type.");

            string? mediaUrl = null;

            if (model.MediaFile != null)
            {
                if (model.MediaFile.ContentType.Contains("image"))
                    mediaUrl = await _cloudinary.UploadImageAsync(model.MediaFile);
                else if (model.MediaFile.ContentType.Contains("video"))
                    mediaUrl = await _cloudinary.UploadVideoAsync(model.MediaFile);
            }

            var postId = Guid.NewGuid();

            var post = new Post
            {
                Id = postId,
                Title = model.Title,
                Description = model.Description,
                MediaUrl = mediaUrl,
                VideoDuration = model.VideoDuration,
                AppUserId = userId,
                SportTypeId = model.SportTypeId,
                IsActive = true
            };

            var log = new ActivityLog
            {
                AppUserId = userId,
                ActionType = ActivityAction.Create,
                EntityType = ActivityEntity.Post,
                EntityId = post.Id.ToString()
            };

            await _unitOfWork.GetRepository<Post>().AddAsync(post);
            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(log);

            var result = await _unitOfWork.CompleteAsync();

            return result > 0
                ? AuthResponseDto.Success("Post created successfully!")
                : AuthResponseDto.Failure("Failed to create post.");
        }


        public async Task<PostResponseDto?> GetPostByIdAsync(Guid postId, string userId)
        {
            var postDto = await _unitOfWork.GetRepository<Post>().GetQueryable()
                .AsNoTracking()
                .Where(p => p.Id == postId && !p.IsDeleted && p.IsActive)
                .Select(p => new PostResponseDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Description = p.Description,
                    MediaUrl = p.MediaUrl,
                    IsActive = p.IsActive,
                    CreatedAt = p.CreatedAt,
                    SportTypeId = p.SportTypeId,


                    VideoDuration = p.VideoDuration,

                    WatchedTime = p.UserProgress.Where(up => up.AppUserId == userId).Select(up => up.WatchedTime).FirstOrDefault(),
                    IsWatched = p.UserProgress.Any(up => up.AppUserId == userId && up.IsWatched),
                    LastWatchedAt = p.UserProgress.Where(up => up.AppUserId == userId).Select(up => (DateTime?)up.LastWatchedAt).FirstOrDefault(),
                    VideoZoomScale = p.UserProgress.Where(up => up.AppUserId == userId).Select(up => up.VideoZoomScale).FirstOrDefault() == 0
                     ? 1.0 : p.UserProgress.Where(up => up.AppUserId == userId).Select(up => up.VideoZoomScale).FirstOrDefault(),


                    Author = new UserSummaryDto
                    {
                        UserId = p.AppUserId,
                        FullName = $"{p.AppUser.Name.FirstName} {p.AppUser.Name.SecondName}",
                        ProfilePictureUrl = p.AppUser.ProfilePicture
                    },

                    LikesCount = p.Likes.Count(l => !l.IsDeleted),
                    CommentsCount = p.Comments.Count(c => !c.IsDeleted),
                    IsLikedByCurrentUser = p.Likes.Any(l => l.AppUserId == userId && !l.IsDeleted),

                    TopLikers = p.Likes
                        .Where(l => !l.IsDeleted)
                        .OrderByDescending(l => l.CreatedAt)
                        .Take(3)
                        .Select(l => new LikerResponseDto
                        {
                            UserId = l.AppUserId,
                            FullName = $"{l.AppUser.Name.FirstName} {l.AppUser.Name.SecondName}",
                            ProfilePictureUrl = l.AppUser.ProfilePicture,
                            CreatedAt = l.CreatedAt
                        }).ToList(),

                    TopComments = p.Comments
                        .Where(c => !c.IsDeleted)
                        .OrderByDescending(c => c.CreatedAt)
                        .Take(3)
                        .Select(c => new CommentResponseDto
                        {
                            CommentId = c.Id,
                            Text = c.Text,
                            CreatedAt = c.CreatedAt,
                            UserId = c.AppUserId,
                            FullName = $"{c.AppUser.Name.FirstName} {c.AppUser.Name.SecondName}",
                            ProfilePictureUrl = c.AppUser.ProfilePicture
                        }).ToList()
                })
                .FirstOrDefaultAsync();

            if (postDto == null) return null;

            var viewLog = new ActivityLog
            {
                AppUserId = userId,
                ActionType = ActivityAction.View,
                EntityType = ActivityEntity.Post,
                EntityId = postId.ToString(),
                Timestamp = DateTime.UtcNow
            };

            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(viewLog);
            await _unitOfWork.CompleteAsync();

            return postDto;
        }


        public async Task<PagedResultDto<PostResponseDto>> GetDiscoveryFeedAsync(
          string currentUserId,
          string? targetUserId = null,
          bool fetchOnlyInactive = false,
          string? searchTerm = null,
          int? sportTypeId = null,
          int pageNumber = 1,
          int pageSize = 10)
        {
            var query = _unitOfWork.GetRepository<Post>().GetQueryable()
                .AsNoTracking()
                .Where(p => !p.IsDeleted);

            if (fetchOnlyInactive)
            {
                if (currentUserId == targetUserId)
                {
                    query = query.Where(p => !p.IsActive);
                }
                else
                {
                    query = query.Where(p => p.IsActive);
                }
            }
            else
            {
                query = query.Where(p => p.IsActive);
            }


            if (!string.IsNullOrWhiteSpace(targetUserId))
            {
                query = query.Where(p => p.AppUserId == targetUserId);
            }


            if (!string.IsNullOrWhiteSpace(searchTerm) || (sportTypeId.HasValue && sportTypeId > 0))
            {
                var logInfo = $"SearchTerm: {searchTerm ?? "None"}, SportTypeId: {sportTypeId ?? 0}";

                var searchLog = new ActivityLog
                {
                    AppUserId = currentUserId,
                    ActionType = ActivityAction.Search,
                    EntityType = ActivityEntity.Post,
                    Timestamp = DateTime.UtcNow,
                    AdditionalInfo = logInfo
                };

                await _unitOfWork.GetRepository<ActivityLog>().AddAsync(searchLog);
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim().ToLower();
                query = query.Where(p => p.Title.ToLower().Contains(searchTerm) ||
                                       p.Description.ToLower().Contains(searchTerm));
            }

            if (sportTypeId.HasValue && sportTypeId > 0)
            {
                query = query.Where(p => p.SportTypeId == sportTypeId.Value);
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new PostResponseDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Description = p.Description,
                    IsActive = p.IsActive,
                    MediaUrl = p.MediaUrl,
                    CreatedAt = p.CreatedAt,
                    SportTypeId = p.SportTypeId,


                    VideoDuration = p.VideoDuration,


                    WatchedTime = p.UserProgress.Where(up => up.AppUserId == currentUserId).Select(up => up.WatchedTime).FirstOrDefault(),
                    IsWatched = p.UserProgress.Any(up => up.AppUserId == currentUserId && up.IsWatched),
                    LastWatchedAt = p.UserProgress.Where(up => up.AppUserId == currentUserId).Select(up => (DateTime?)up.LastWatchedAt).FirstOrDefault(),
                    VideoZoomScale = p.UserProgress.Where(up => up.AppUserId == currentUserId).Select(up => up.VideoZoomScale).FirstOrDefault() == 0
                     ? 1.0 : p.UserProgress.Where(up => up.AppUserId == currentUserId).Select(up => up.VideoZoomScale).FirstOrDefault(),


                    Author = new UserSummaryDto
                    {
                        UserId = p.AppUserId,
                        FullName = $"{p.AppUser.Name.FirstName} {p.AppUser.Name.SecondName}",
                        ProfilePictureUrl = p.AppUser.ProfilePicture
                    },

                    LikesCount = p.Likes.Count(l => !l.IsDeleted),
                    CommentsCount = p.Comments.Count(c => !c.IsDeleted),
                    IsLikedByCurrentUser = p.Likes.Any(l => l.AppUserId == currentUserId && !l.IsDeleted),

                    // Efficiently fetch top 3 Likes
                    TopLikers = p.Likes
                        .Where(l => !l.IsDeleted)
                        .OrderByDescending(l => l.CreatedAt)
                        .Take(3)
                        .Select(l => new LikerResponseDto
                        {
                            UserId = l.AppUserId,
                            FullName = $"{l.AppUser.Name.FirstName} {l.AppUser.Name.SecondName}",
                            ProfilePictureUrl = l.AppUser.ProfilePicture,
                            CreatedAt = l.CreatedAt
                        }).ToList(),

                    // Efficiently fetch top 3 Comments
                    TopComments = p.Comments
                        .Where(c => !c.IsDeleted)
                        .OrderByDescending(c => c.CreatedAt)
                        .Take(3)
                        .Select(c => new CommentResponseDto
                        {
                            CommentId = c.Id,
                            Text = c.Text,
                            CreatedAt = c.CreatedAt,
                            UserId = c.AppUserId,
                            FullName = $"{c.AppUser.Name.FirstName} {c.AppUser.Name.SecondName}",
                            ProfilePictureUrl = c.AppUser.ProfilePicture
                        }).ToList()
                })
                .ToListAsync();

            await _unitOfWork.CompleteAsync();

            return new PagedResultDto<PostResponseDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }


        public async Task<AuthResponseDto> UpdatePostAsync(Guid postId, PostDetailsFormDto model, string userId)
        {

            var post = await _unitOfWork.GetRepository<Post>().GetByIdAsync(postId);

            if (post == null || post.AppUserId != userId)
                return AuthResponseDto.Failure("Unauthorized or Post not found.");


            var sportExists = await _unitOfWork.GetRepository<SportTypeEntity>()
               .GetQueryable()
               .AnyAsync(s => s.Id == model.SportTypeId);

            if (!sportExists)
                return AuthResponseDto.Failure("Invalid Sport Type.");


            post.Title = model.Title;
            post.Description = model.Description;
            post.VideoDuration = model.VideoDuration;
            post.SportTypeId = model.SportTypeId;
            // Sure
            post.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.GetRepository<Post>().Update(post);


            if (model.MediaFile != null)
            {
                if (model.MediaFile.ContentType.Contains("image"))
                    post.MediaUrl = await _cloudinary.UploadImageAsync(model.MediaFile);
                else if (model.MediaFile.ContentType.Contains("video"))
                    post.MediaUrl = await _cloudinary.UploadVideoAsync(model.MediaFile);
            }

            var log = new ActivityLog
            {
                AppUserId = userId,
                ActionType = ActivityAction.Edit, // Enum
                EntityType = ActivityEntity.Post,
                EntityId = postId.ToString(),
                Timestamp = DateTime.UtcNow
            };

            //_unitOfWork.Posts.Update(post);
            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(log);

            var result = await _unitOfWork.CompleteAsync();

            return result > 0
                ? AuthResponseDto.Success("Post updated successfully.")
                : AuthResponseDto.Failure("No changes were made or update failed.");
        }



        public async Task<AuthResponseDto> DeletePostAsync(Guid postId, string userId)
        {
            var now = DateTime.UtcNow;

            // Bulk Update
            var affectedRows = await _unitOfWork.GetRepository<Post>().GetQueryable()
                .Where(p => p.Id == postId && p.AppUserId == userId && !p.IsDeleted)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(p => p.IsDeleted, true)
                    .SetProperty(p => p.DeletedAt, now));

            if (affectedRows == 0)
                return AuthResponseDto.Failure("Unauthorized or Post not found.");

            await _unitOfWork.GetRepository<PostComment>().GetQueryable()
                .Where(c => c.PostId == postId && !c.IsDeleted)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(c => c.IsDeleted, true)
                    .SetProperty(c => c.DeletedAt, now));

            await _unitOfWork.GetRepository<PostLike>().GetQueryable()
                .Where(l => l.PostId == postId && !l.IsDeleted)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(l => l.IsDeleted, true)
                    .SetProperty(l => l.DeletedAt, now));

            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                AppUserId = userId,
                ActionType = ActivityAction.Delete,
                EntityType = ActivityEntity.Post,
                EntityId = postId.ToString(),
                Timestamp = now
            });

            await _unitOfWork.CompleteAsync();

            return AuthResponseDto.Success("Post and all interactions were soft-deleted efficiently.");
        }


        public async Task<PagedResultDto<LikerResponseDto>> GetPostLikesPagedAsync(Guid postId, int pageNumber, int pageSize)
        {
            var query = _unitOfWork.GetRepository<PostLike>().GetQueryable()
                .AsNoTracking()
                .Where(l => l.PostId == postId && !l.IsDeleted);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(l => l.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(l => new LikerResponseDto
                {
                    UserId = l.AppUserId,
                    FullName = $"{l.AppUser.Name.FirstName} {l.AppUser.Name.SecondName}",
                    ProfilePictureUrl = l.AppUser.ProfilePicture,
                    CreatedAt = l.CreatedAt
                }).ToListAsync();

            return new PagedResultDto<LikerResponseDto> { Items = items, TotalCount = totalCount, PageNumber = pageNumber, PageSize = pageSize };
        }



        public async Task<PagedResultDto<CommentResponseDto>> GetPostCommentsPagedAsync(Guid postId, int pageNumber, int pageSize)
        {
            var query = _unitOfWork.GetRepository<PostComment>().GetQueryable()
                .AsNoTracking()
                .Where(c => c.PostId == postId && !c.IsDeleted);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new CommentResponseDto
                {
                    CommentId = c.Id,
                    Text = c.Text,
                    UserId = c.AppUserId,
                    FullName = $"{c.AppUser.Name.FirstName} {c.AppUser.Name.SecondName}",
                    ProfilePictureUrl = c.AppUser.ProfilePicture,
                    CreatedAt = c.CreatedAt
                }).ToListAsync();

            return new PagedResultDto<CommentResponseDto> { Items = items, TotalCount = totalCount, PageNumber = pageNumber, PageSize = pageSize };
        }



        public async Task<AuthResponseDto> ToggleLikeAsync(Guid postId, string userId)
        {
            // Post used in notification
            var post = await _unitOfWork.GetRepository<Post>().GetQueryable()
               .AsNoTracking()
               .FirstOrDefaultAsync(p => p.Id == postId);
            if (post == null)
                return AuthResponseDto.Failure("Post not found.");


            var existingLike = await _unitOfWork.GetRepository<PostLike>().GetQueryable()
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(l => l.PostId == postId && l.AppUserId == userId); // My likes

            var now = DateTime.UtcNow;
            string message;
            ActivityAction action;

            if (existingLike != null)
            {
                /*
                if (!existingLike.IsDeleted)
                {
                    // (Un-like)
                    existingLike.IsDeleted = true;
                    existingLike.DeletedAt = now;
                    message = "Like removed successfully!";
                    action = ActivityAction.Unlike;
                }
                else
                {
                    // (Re-like)
                    existingLike.IsDeleted = false;
                    existingLike.UpdatedAt = now;
                    existingLike.DeletedAt = null;
                    message = "Post liked successfully!";
                    action = ActivityAction.Like;
                }
                */

                existingLike.IsDeleted = !existingLike.IsDeleted;
                existingLike.UpdatedAt = now;
                existingLike.DeletedAt = existingLike.IsDeleted ? now : null;

                message = existingLike.IsDeleted ? "Like removed successfully!" : "Post liked successfully!";
                action = existingLike.IsDeleted ? ActivityAction.Unlike : ActivityAction.Like;

                _unitOfWork.GetRepository<PostLike>().Update(existingLike);
            }
            else
            {
                var newLike = new PostLike
                {
                    Id = Guid.NewGuid(),
                    PostId = postId,
                    AppUserId = userId,
                    IsDeleted = false
                };
                await _unitOfWork.GetRepository<PostLike>().AddAsync(newLike);
                message = "Post liked successfully!";
                action = ActivityAction.Like;
            }

            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                AppUserId = userId,
                ActionType = action,
                EntityType = ActivityEntity.Post,
                EntityId = postId.ToString(),
                Timestamp = now
            });

            var result = await _unitOfWork.CompleteAsync();

            if (result > 0 && action == ActivityAction.Like && post.AppUserId != userId)
            {
                await _notificationService.SendNotificationAsync(
                    receiverIds: new List<string> { post.AppUserId }, 
                    senderId: userId,                                
                    title: "New Like",
                    body: "Someone liked your post.",
                    type: NotificationType.PostLike,
                    relatedEntityId: postId.ToString() 
                );
            }

            return AuthResponseDto.Success(message);
        }



        public async Task<AuthResponseDto> AddCommentAsync(Guid postId, string userId, string text)
        {
            // Post used in notification
            var post = await _unitOfWork.GetRepository<Post>().GetQueryable()
               .AsNoTracking()
               .FirstOrDefaultAsync(p => p.Id == postId);

            if (post == null)
                return AuthResponseDto.Failure("Post not found.");
            var commentId = Guid.NewGuid();

            var comment = new PostComment
            {
                Id = commentId,
                PostId = postId,
                AppUserId = userId,
                Text = text
            };

            var log = new ActivityLog
            {
                AppUserId = userId,
                ActionType = ActivityAction.Comment,
                EntityType = ActivityEntity.Comment,
                EntityId = commentId.ToString(),
                ParentEntityId = postId.ToString(),
                AdditionalInfo = text
            };

            await _unitOfWork.GetRepository<PostComment>().AddAsync(comment);
            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(log);

            var result = await _unitOfWork.CompleteAsync();
            if (result > 0 && post.AppUserId != userId)
            {
                await _notificationService.SendNotificationAsync(
                    receiverIds: new List<string> { post.AppUserId },
                    senderId: userId,
                    title: "New Comment",
                    body: "Someone commented on your post.",
                    type: NotificationType.PostComment,
                    relatedEntityId: postId.ToString()
                );
            }

            return result > 0
                ? AuthResponseDto.Success("Comment added successfully.")
                : AuthResponseDto.Failure("Failed to add comment.");
        }



        public async Task<AuthResponseDto> UpdateCommentAsync(Guid commentId, string userId, CommentFormDto model)
        {
            var comment = await _unitOfWork.GetRepository<PostComment>().GetByIdAsync(commentId);

            if (comment == null || comment.AppUserId != userId || comment.IsDeleted)
                return AuthResponseDto.Failure("Unauthorized or comment not found.");

            comment.Text = model.Text;
            comment.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                AppUserId = userId,
                ActionType = ActivityAction.Edit,
                EntityType = ActivityEntity.Comment,
                EntityId = commentId.ToString(),
                ParentEntityId = comment.PostId.ToString(),
                AdditionalInfo = model.Text,
                Timestamp = DateTime.UtcNow
            });

            var result = await _unitOfWork.CompleteAsync();

            return result > 0 ? AuthResponseDto.Success("Comment updated.") : AuthResponseDto.Failure("Update of comment failed.");
        }



        public async Task<AuthResponseDto> DeleteCommentAsync(Guid commentId, string userId)
        {

            var comment = await _unitOfWork.GetRepository<PostComment>().GetByIdAsync(commentId);

            if (comment == null || comment.AppUserId != userId || comment.IsDeleted)
                return AuthResponseDto.Failure("Unauthorized or comment not found.");

            var now = DateTime.UtcNow;

            comment.IsDeleted = true;
            comment.DeletedAt = now;

            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                AppUserId = userId,
                ActionType = ActivityAction.Delete,
                EntityType = ActivityEntity.Comment,
                EntityId = commentId.ToString(),
                ParentEntityId = comment.PostId.ToString(),
                Timestamp = now
            });

            var result = await _unitOfWork.CompleteAsync();

            return result > 0
                ? AuthResponseDto.Success("Comment deleted successfully.")
                : AuthResponseDto.Failure("Delete operation failed.");
        }



        public async Task<AuthResponseDto> TogglePostActiveAsync(Guid postId, string userId)
        {
            var post = await _unitOfWork.GetRepository<Post>().GetByIdAsync(postId);

            if (post == null || post.AppUserId != userId || post.IsDeleted)
                return AuthResponseDto.Failure("Unauthorized or Post not found.");

            post.IsActive = !post.IsActive;

            var actionType = post.IsActive ? ActivityAction.Activate : ActivityAction.Deactivate;

            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                AppUserId = userId,
                ActionType = actionType,
                EntityType = ActivityEntity.Post,
                EntityId = postId.ToString(),
                AdditionalInfo = $"Post visibility changed to {post.IsActive}"
            });

            var result = await _unitOfWork.CompleteAsync();

            return result > 0
                ? AuthResponseDto.Success($"Post is now {(post.IsActive ? "Active" : "Inactive")}")
                : AuthResponseDto.Failure("Failed to update post status.");
        }




        public async Task<AuthResponseDto> UpdatePostProgressAsync(Guid postId, ProgressUpdateDto dto, string userId)
        {
            var progressRepo = _unitOfWork.GetRepository<UserPostProgress>();
            var progress = await progressRepo.GetQueryable()
                .FirstOrDefaultAsync(p => p.PostId == postId && p.AppUserId == userId);

            bool isFirstTimeCompleting = false;

            if (progress == null)
            {
                progress = new UserPostProgress
                {
                    PostId = postId,
                    AppUserId = userId,
                    WatchedTime = dto.WatchedTime,
                    IsWatched = dto.IsWatched,
                    VideoZoomScale = dto.ZoomScale > 0 ? dto.ZoomScale : 1.0,
                    LastWatchedAt = DateTime.UtcNow
                };
                await progressRepo.AddAsync(progress);
                if (dto.IsWatched) isFirstTimeCompleting = true;
            }
            else
            {
                if (dto.IsWatched && !progress.IsWatched) isFirstTimeCompleting = true;

                progress.WatchedTime = dto.WatchedTime;
                progress.IsWatched = dto.IsWatched;
                progress.VideoZoomScale = dto.ZoomScale > 0 ? dto.ZoomScale : 1.0;
                progress.LastWatchedAt = DateTime.UtcNow;
                progress.UpdatedAt = DateTime.UtcNow;
            }

            if (isFirstTimeCompleting)
            {
                await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
                {
                    ActionType = ActivityAction.Complete,
                    EntityType = ActivityEntity.Post,
                    EntityId = postId.ToString(),
                    AppUserId = userId,
                    AdditionalInfo = "Post Video First-Time Completion"
                });
            }

            var result = await _unitOfWork.CompleteAsync();
            return result > 0 ? AuthResponseDto.Success("Progress updated.") : AuthResponseDto.Failure("Error saving progress.");
        }
    }

}
