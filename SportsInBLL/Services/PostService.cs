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
        private readonly IRecommendationService _recommendationService;

        //public PostService(IUnitOfWork unitOfWork, ICloudinaryService cloudinary,INotificationService notificationService)
        public PostService(IUnitOfWork unitOfWork, ICloudinaryService cloudinary, INotificationService notificationService, IRecommendationService recommendationService)
        {
            _unitOfWork = unitOfWork;
            _cloudinary = cloudinary;
            _notificationService = notificationService;
            _recommendationService = recommendationService;
        }

        public async Task<AuthResponseDto> CreatePostAsync(PostDetailsFormDto model, string userId)
        {
            // 1. التعديل هنا: هنجيب الكيان نفسه عشان محتاجين اسمه للـ Labels
            var sport = await _unitOfWork.GetRepository<SportTypeEntity>()
                .GetQueryable()
                .FirstOrDefaultAsync(s => s.Id == model.SportTypeId);

            if (sport == null)
                return AuthResponseDto.Failure("Invalid Sport Type.");

            string? mediaUrl = null;

            // 2. هنجهز لستة نحط فيها الـ Labels بتاعتنا
            var labelsList = new List<string> { "post" };

            // هنضيف اسم الرياضة للـ Labels (شيلنا المسافات عشان Gorse بيحب الكلمة واحدة)
            labelsList.Add($"{sport.Name.Replace(" ", "")}");

            if (model.MediaFile != null)
            {
                if (model.MediaFile.ContentType.Contains("image"))
                {
                    mediaUrl = await _cloudinary.UploadImageAsync(model.MediaFile);
                    labelsList.Add("Image"); // Label للصورة
                }
                else if (model.MediaFile.ContentType.Contains("video"))
                {
                    mediaUrl = await _cloudinary.UploadVideoAsync(model.MediaFile);
                    labelsList.Add("Video"); // Label للفيديو
                }
            }
            else
            {
                labelsList.Add("TextOnly"); // لو مفيش ميديا خالص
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
                IsActive = true,
                // 3. التعديل هنا: هنحول اللستة لـ String مفصول بفاصلة ونحفظه
                GorseLabels = string.Join(",", labelsList)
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

            if (result > 0)
            {
                // 1. تسجيل البوست في جورس
                await _recommendationService.SyncItemAsync(
                    itemId: post.Id.ToString(),
                    categories: new List<string> { "post" },
                    labels: labelsList
                );

                // 2. تسجيل إن اليوزر ده عمل كريت للبوست
                await _recommendationService.SendFeedbackAsync(
                    feedbackType: "Create", // نوع التفاعل
                    userId: userId,
                    itemId: post.Id.ToString(),
                    entityType: ActivityEntity.Post,
                    actionType: ActivityAction.Create
                );

                return AuthResponseDto.Success("Post created successfully!");
            }

            return AuthResponseDto.Failure("Failed to create post.");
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

            // ===== إضافة جورس: تسجيل مشاهدة (Read Feedback) =====
            await _recommendationService.SendFeedbackAsync(
                feedbackType: "View",
                userId: userId,
                itemId: postId.ToString(),
                entityType: ActivityEntity.Post,
                actionType: ActivityAction.View
            );
            return postDto;
        }


        //public async Task<PagedResultDto<PostResponseDto>> GetDiscoveryFeedAsync(
        //  string currentUserId,
        //  string? targetUserId = null,
        //  bool fetchOnlyInactive = false,
        //  string? searchTerm = null,
        //  int? sportTypeId = null,
        //  int pageNumber = 1,
        //  int pageSize = 10)
        //{
        //    var query = _unitOfWork.GetRepository<Post>().GetQueryable()
        //        .AsNoTracking()
        //        .Where(p => !p.IsDeleted);

        //    if (fetchOnlyInactive)
        //    {
        //        if (currentUserId == targetUserId)
        //        {
        //            query = query.Where(p => !p.IsActive);
        //        }
        //        else
        //        {
        //            query = query.Where(p => p.IsActive);
        //        }
        //    }
        //    else
        //    {
        //        query = query.Where(p => p.IsActive);
        //    }


        //    if (!string.IsNullOrWhiteSpace(targetUserId))
        //    {
        //        query = query.Where(p => p.AppUserId == targetUserId);
        //    }


        //    if (!string.IsNullOrWhiteSpace(searchTerm) || (sportTypeId.HasValue && sportTypeId > 0))
        //    {
        //        var logInfo = $"SearchTerm: {searchTerm ?? "None"}, SportTypeId: {sportTypeId ?? 0}";

        //        var searchLog = new ActivityLog
        //        {
        //            AppUserId = currentUserId,
        //            ActionType = ActivityAction.Search,
        //            EntityType = ActivityEntity.Post,
        //            Timestamp = DateTime.UtcNow,
        //            AdditionalInfo = logInfo
        //        };

        //        await _unitOfWork.GetRepository<ActivityLog>().AddAsync(searchLog);
        //    }

        //    if (!string.IsNullOrWhiteSpace(searchTerm))
        //    {
        //        searchTerm = searchTerm.Trim().ToLower();
        //        query = query.Where(p => p.Title.ToLower().Contains(searchTerm) ||
        //                               p.Description.ToLower().Contains(searchTerm));
        //    }

        //    if (sportTypeId.HasValue && sportTypeId > 0)
        //    {
        //        query = query.Where(p => p.SportTypeId == sportTypeId.Value);
        //    }

        //    var totalCount = await query.CountAsync();

        //    var items = await query
        //        .OrderByDescending(p => p.CreatedAt)
        //        .Skip((pageNumber - 1) * pageSize)
        //        .Take(pageSize)
        //        .Select(p => new PostResponseDto
        //        {
        //            Id = p.Id,
        //            Title = p.Title,
        //            Description = p.Description,
        //            IsActive = p.IsActive,
        //            MediaUrl = p.MediaUrl,
        //            CreatedAt = p.CreatedAt,
        //            SportTypeId = p.SportTypeId,

        //            Author = new UserSummaryDto
        //            {
        //                UserId = p.AppUserId,
        //                FullName = $"{p.AppUser.Name.FirstName} {p.AppUser.Name.SecondName}",
        //                ProfilePictureUrl = p.AppUser.ProfilePicture
        //            },

        //            LikesCount = p.Likes.Count(l => !l.IsDeleted),
        //            CommentsCount = p.Comments.Count(c => !c.IsDeleted),
        //            IsLikedByCurrentUser = p.Likes.Any(l => l.AppUserId == currentUserId && !l.IsDeleted),

        //            // Efficiently fetch top 3 Likes
        //            TopLikers = p.Likes
        //                .Where(l => !l.IsDeleted)
        //                .OrderByDescending(l => l.CreatedAt)
        //                .Take(3)
        //                .Select(l => new LikerResponseDto
        //                {
        //                    UserId = l.AppUserId,
        //                    FullName = $"{l.AppUser.Name.FirstName} {l.AppUser.Name.SecondName}",
        //                    ProfilePictureUrl = l.AppUser.ProfilePicture,
        //                    CreatedAt = l.CreatedAt
        //                }).ToList(),

        //            // Efficiently fetch top 3 Comments
        //            TopComments = p.Comments
        //                .Where(c => !c.IsDeleted)
        //                .OrderByDescending(c => c.CreatedAt)
        //                .Take(3)
        //                .Select(c => new CommentResponseDto
        //                {
        //                    CommentId = c.Id,
        //                    Text = c.Text,
        //                    CreatedAt = c.CreatedAt,
        //                    UserId = c.AppUserId,
        //                    FullName = $"{c.AppUser.Name.FirstName} {c.AppUser.Name.SecondName}",
        //                    ProfilePictureUrl = c.AppUser.ProfilePicture
        //                }).ToList()
        //        })
        //        .ToListAsync();

        //    await _unitOfWork.CompleteAsync();


        //    return new PagedResultDto<PostResponseDto>
        //    {
        //        Items = items,
        //        TotalCount = totalCount,
        //        PageNumber = pageNumber,
        //        PageSize = pageSize
        //    };
        //}

        public async Task<PagedResultDto<PostResponseDto>> GetDiscoveryFeedAsync(
         string currentUserId,
         string? targetUserId = null,
         bool fetchOnlyInactive = false,
         string? searchTerm = null,
         int? sportTypeId = null,
         int pageNumber = 1,
         int pageSize = 10)
        {
            bool isMainFeed = string.IsNullOrWhiteSpace(targetUserId) &&
                  string.IsNullOrWhiteSpace(searchTerm) &&
                  (!sportTypeId.HasValue || sportTypeId <= 0) &&
                  !fetchOnlyInactive;

            List<string> gorseIds = new List<string>();
            int currentOffset = (pageNumber - 1) * pageSize;
            if (isMainFeed)
            {
                if (!string.IsNullOrWhiteSpace(currentUserId))
                {

                    gorseIds = await _recommendationService.GetRecommendationsAsync(currentUserId, "post", pageSize, currentOffset);
                    // 2. لو مفيش ترشيحات (يوزر جديد)، نجيب البوستات الأكثر شعبية
                    if (gorseIds == null || !gorseIds.Any())
                    {
                        gorseIds = await _recommendationService.GetPopularAsync("", pageSize, currentOffset);
                    }
                }
                else
                {
                    // 3. زائر (Guest): نجيب البوستات الأكثر شعبية مباشرة
                    gorseIds = await _recommendationService.GetPopularAsync("", pageSize, currentOffset);
                }
            }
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
            List<PostResponseDto> items = new List<PostResponseDto>();
            if (gorseIds.Any())
            {
                // تحويل الستيرنج لـ Guid
                var guidIds = gorseIds
                .Select(id => id.Replace("post_", "")) // بنشيل البريفيكس
                .Where(id => Guid.TryParse(id, out _)) // نتأكد إنه Guid سليم
                .Select(Guid.Parse)
                .ToList();
                // هنجيب الداتا من غير Skip و Take لأن جورس مدينا العدد المطلوب جاهز
                var gorseItems = await query
                    .Where(p => guidIds.Contains(p.Id))
                    .Select(p => new PostResponseDto
                    {
                        Id = p.Id,
                        Title = p.Title,
                        Description = p.Description,
                        IsActive = p.IsActive,
                        MediaUrl = p.MediaUrl,
                        CreatedAt = p.CreatedAt,
                        SportTypeId = p.SportTypeId,
                        Author = new UserSummaryDto
                        {
                            UserId = p.AppUserId,
                            FullName = $"{p.AppUser.Name.FirstName} {p.AppUser.Name.SecondName}",
                            ProfilePictureUrl = p.AppUser.ProfilePicture
                        },
                        LikesCount = p.Likes.Count(l => !l.IsDeleted),
                        CommentsCount = p.Comments.Count(c => !c.IsDeleted),
                        IsLikedByCurrentUser = p.Likes.Any(l => l.AppUserId == currentUserId && !l.IsDeleted),
                        TopLikers = p.Likes.Where(l => !l.IsDeleted).OrderByDescending(l => l.CreatedAt).Take(3)
                            .Select(l => new LikerResponseDto
                            {
                                UserId = l.AppUserId,
                                FullName = $"{l.AppUser.Name.FirstName} {l.AppUser.Name.SecondName}",
                                ProfilePictureUrl = l.AppUser.ProfilePicture,
                                CreatedAt = l.CreatedAt
                            }).ToList(),
                        TopComments = p.Comments.Where(c => !c.IsDeleted).OrderByDescending(c => c.CreatedAt).Take(3)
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

                items = gorseItems.OrderBy(i => gorseIds.IndexOf(i.Id.ToString())).ToList();
            }
            else
            {

                items = await query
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
            }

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

            // 1. نتأكد إن الرياضة موجودة ونجيب اسمها
            var sport = await _unitOfWork.GetRepository<SportTypeEntity>()
               .GetQueryable()
               .FirstOrDefaultAsync(s => s.Id == model.SportTypeId);

            if (sport == null)
                return AuthResponseDto.Failure("Invalid Sport Type.");

            post.Title = model.Title;
            post.Description = model.Description;
            post.VideoDuration = model.VideoDuration;
            post.SportTypeId = model.SportTypeId;
            post.UpdatedAt = DateTime.UtcNow;

            // 2. نجهز الـ Labels الجديدة بناءً على التعديل
            var labelsList = new List<string> { "post", $"{sport.Name.Replace(" ", "")}" };

            _unitOfWork.GetRepository<Post>().Update(post);


            if (model.MediaFile != null)
            {
                if (model.MediaFile.ContentType.Contains("image"))
                {
                    post.MediaUrl = await _cloudinary.UploadImageAsync(model.MediaFile);
                    labelsList.Add("Image");
                }
                else if (model.MediaFile.ContentType.Contains("video"))
                {
                    post.MediaUrl = await _cloudinary.UploadVideoAsync(model.MediaFile);
                    labelsList.Add("Video");
                }
            }
            else
            {
                // لو مفيش ملف جديد اترفع، نشوف القديم كان إيه عشان نحتفظ بالـ Label بتاعه
                if (!string.IsNullOrEmpty(post.MediaUrl))
                {
                    labelsList.Add(post.MediaUrl.Contains("video", StringComparison.OrdinalIgnoreCase) ? "Video" : "Image");
                }
                else
                {
                    labelsList.Add("TextOnly");
                }
            }

            // 3. نحدث الـ Labels في الداتابيز
            post.GorseLabels = string.Join(",", labelsList);

            var log = new ActivityLog
            {
                AppUserId = userId,
                ActionType = ActivityAction.Edit,
                EntityType = ActivityEntity.Post,
                EntityId = postId.ToString(),
                Timestamp = DateTime.UtcNow
            };

            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(log);

            var result = await _unitOfWork.CompleteAsync();

            if (result > 0)
            {
                // 1. تحديث الـ Item (عملناها الخطوة اللي فاتت)
                await _recommendationService.SyncItemAsync(postId.ToString(), new List<string> { "post" }, labelsList);


                return AuthResponseDto.Success("Post updated successfully.");
            }
            else
            {
                return AuthResponseDto.Failure("No changes were made or update failed.");
            }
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

            // 1. إخفاء الـ Item (عملناها الخطوة اللي فاتت)
            await _recommendationService.SyncItemAsync(postId.ToString(), new List<string> { "post" }, new List<string>(), isHidden: true);

            await _notificationService.DeleteRelatedNotificationsAsync(postId.ToString(), NotificationType.PostLike, null);
            await _notificationService.DeleteRelatedNotificationsAsync(postId.ToString(), NotificationType.PostComment, null);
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

            if (action == ActivityAction.Like)
            {
                await _recommendationService.SendFeedbackAsync(
                    feedbackType: "Like",
                    userId: userId,
                    itemId: postId.ToString(),
                    entityType: ActivityEntity.Post,
                    actionType: ActivityAction.Like
                );
            }
            else if (action == ActivityAction.Unlike && result > 0)
            {
                await _recommendationService.DeleteFeedbackAsync(
                    feedbackType: "Like",
                    userId: userId,
                    itemId: postId.ToString(),
                    entityType: ActivityEntity.Post
                );

                await _notificationService.DeleteRelatedNotificationsAsync(postId.ToString(), NotificationType.PostLike, userId);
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

            if (result > 0)
            {
                // ===== إضافة جورس: تسجيل تعليق (Comment Feedback) =====
                await _recommendationService.SendFeedbackAsync(
                    feedbackType: "Comment",
                    userId: userId,
                    itemId: postId.ToString(), // 💡 لاحظي استخدمنا postId مش commentId
                    entityType: ActivityEntity.Post,
                    actionType: ActivityAction.Comment
                );

                return AuthResponseDto.Success("Comment added successfully.");
            }
            else
            {
                return AuthResponseDto.Failure("Failed to add comment.");
            }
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


            if (result > 0)
            {

                return AuthResponseDto.Success("Comment updated.");
            }
            else
            {
                return AuthResponseDto.Failure("Update of comment failed.");
            }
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
            if (result > 0)
            {
                var hasOtherComments = await _unitOfWork.GetRepository<PostComment>().GetQueryable()
                .AnyAsync(c => c.PostId == comment.PostId && c.AppUserId == userId && !c.IsDeleted);

                if (!hasOtherComments)
                {
                    await _recommendationService.DeleteFeedbackAsync(
                        "Comment", userId, comment.PostId.ToString(), ActivityEntity.Post);
                }

                await _notificationService.DeleteRelatedNotificationsAsync(comment.PostId.ToString(), NotificationType.PostComment, userId);
                return AuthResponseDto.Success("Comment deleted successfully.");
            }
            else
            {
                return AuthResponseDto.Failure("Delete operation failed.");
            }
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

            if (result > 0)
            {
                var labelsList = string.IsNullOrWhiteSpace(post.GorseLabels)
               ? new List<string>()
               : post.GorseLabels.Split(',').Select(l => l.Trim()).ToList();
                // 1. إخفاء أو إظهار الـ Item (عملناها الخطوة اللي فاتت)
                await _recommendationService.SyncItemAsync(postId.ToString(), new List<string> { "post" }, labelsList, isHidden: !post.IsActive);



                return AuthResponseDto.Success($"Post is now {(post.IsActive ? "Active" : "Inactive")}");
            }
            else
            {
                return AuthResponseDto.Failure("Failed to update post status.");
            }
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
