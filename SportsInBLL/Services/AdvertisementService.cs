using Microsoft.EntityFrameworkCore;
using SportsInBLL.DTOs;
using SportsInBLL.DTOs.Advertisements;
using SportsInBLL.DTOs.Courses;
using SportsInBLL.DTOs.Posts;
using SportsInBLL.DTOs.Shared;
using SportsInBLL.Interfaces;
using SportsInDAL.Data.Entities;
using SportsInDAL.Data.Entities.Advertisements;
using SportsInDAL.Data.Entities.Enums;
using SportsInDAL.Data.Entities.Enums.Advertisements;
using SportsInDAL.Data.Entities.Enums.Notifications;
using SportsInDAL.Data.Entities.Payments;
using SportsInDAL.Repositories;

namespace SportsInBLL.Services
{
    public class AdvertisementService : IAdvertisementService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICloudinaryService _cloudinary;
        private readonly INotificationService _notificationService;

        public AdvertisementService(IUnitOfWork unitOfWork, ICloudinaryService cloudinary,INotificationService notificationService)
        {
            _unitOfWork = unitOfWork;
            _cloudinary = cloudinary;
            _notificationService = notificationService;
        }

        public async Task<AuthResponseDto> CreateAdAsync(AdFormDto dto, string userId)
        {
            if (dto.EndDate <= dto.StartDate)
            {
                return AuthResponseDto.Failure("End date must be strictly after the start date.");
            }

            var activeSub = await _unitOfWork.GetRepository<UserSubscription>().GetQueryable()
                .Where(s => s.AppUserId == userId && s.IsActive && s.EndDate > DateTime.UtcNow)
                .OrderByDescending(s => s.StartDate)
                .Select(s => new { s.AdsUsedThisMonth, s.SubscriptionPlan.MonthlyAdLimit, s.Id })
                .FirstOrDefaultAsync();

            bool isFreeFromPackage = activeSub != null && activeSub.AdsUsedThisMonth < activeSub.MonthlyAdLimit;

            string? mediaUrl = null;

            if (dto.MediaFile != null)
            {
                if (dto.MediaFile.ContentType.Contains("image"))
                    mediaUrl = await _cloudinary.UploadImageAsync(dto.MediaFile);
                else if (dto.MediaFile.ContentType.Contains("video"))
                    mediaUrl = await _cloudinary.UploadVideoAsync(dto.MediaFile);
            }


            var ad = new Advertisement
            {
                Id = Guid.NewGuid(),
                Title = dto.Title,
                Description = dto.Description,
                MediaUrl = mediaUrl,
                Price = isFreeFromPackage ? 0 : dto.Price,
                ActionUrl = dto.ActionUrl,
                ActionText = dto.ActionText,
                IsPaid = isFreeFromPackage,
                IsActive = isFreeFromPackage,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                SportTypeId = dto.SportTypeId,
                AppUserId = userId,
                VideoDuration = dto.VideoDuration
            };

            foreach (var audience in dto.TargetAudiences)
            {
                ad.TargetAudiences.Add(new AdTargetAudience
                {
                    Audience = audience,
                    AppUserId = userId
                });
            }

            if (isFreeFromPackage)
            {
                var subToUpdate = await _unitOfWork.GetRepository<UserSubscription>().GetByIdAsync(activeSub!.Id);
                subToUpdate!.AdsUsedThisMonth++;
            }

            await _unitOfWork.GetRepository<Advertisement>().AddAsync(ad);

            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                ActionType = ActivityAction.Create,
                EntityType = ActivityEntity.Advertisement,
                EntityId = ad.Id.ToString(),
                AppUserId = userId,
                AdditionalInfo = isFreeFromPackage ? "Created via Subscription Package" : "Awaiting Individual Payment"
            });

            await _unitOfWork.CompleteAsync();
            return isFreeFromPackage
                ? AuthResponseDto.Success("Ad created and activated successfully via Subscription package!")
                : AuthResponseDto.Success("Ad created. Please proceed to payment for activation.");
        }


        public async Task<AuthResponseDto> UpdateAdAsync(Guid adId, AdFormDto dto, string userId)
        {
            var adRepo = _unitOfWork.GetRepository<Advertisement>();

            var ad = await adRepo.GetQueryable()
                .FirstOrDefaultAsync(a => a.Id == adId && a.AppUserId == userId);

            if (ad == null || ad.IsDeleted)
                return AuthResponseDto.Failure("Unauthorized or Ad not found.");

            if (dto.EndDate <= dto.StartDate)
            {
                return AuthResponseDto.Failure("End date must be strictly after the start date.");
            }

            ad.Title = dto.Title;
            ad.Description = dto.Description;
            ad.StartDate = dto.StartDate;
            ad.EndDate = dto.EndDate;
            ad.Price = dto.Price;
            ad.ActionUrl = dto.ActionUrl;
            ad.ActionText = dto.ActionText;
            ad.SportTypeId = dto.SportTypeId;
            ad.VideoDuration = dto.VideoDuration;
            ad.UpdatedAt = DateTime.UtcNow;


            if (dto.MediaFile != null)
            {
                if (dto.MediaFile.ContentType.Contains("image"))
                    ad.MediaUrl = await _cloudinary.UploadImageAsync(dto.MediaFile);
                else if (dto.MediaFile.ContentType.Contains("video"))
                    ad.MediaUrl = await _cloudinary.UploadVideoAsync(dto.MediaFile);
            }

            adRepo.Update(ad);


            var targetRepo = _unitOfWork.GetRepository<AdTargetAudience>();
            var existingAudiences = await targetRepo.GetQueryable()
                .Where(ta => ta.AdvertisementId == adId).ToListAsync();

            foreach (var target in existingAudiences)
                targetRepo.Delete(target);

            foreach (var audience in dto.TargetAudiences)
            {
                ad.TargetAudiences.Add(new AdTargetAudience
                {
                    Audience = audience,
                    AppUserId = userId
                });
            }

            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                AppUserId = userId,
                ActionType = ActivityAction.Edit,
                EntityType = ActivityEntity.Advertisement,
                EntityId = adId.ToString()
            });

            var result = await _unitOfWork.CompleteAsync();
            return result > 0 ? AuthResponseDto.Success("Advertisement updated successfully!") : AuthResponseDto.Failure("Update failed.");
        }


        public async Task<AuthResponseDto> DeleteAdAsync(Guid adId, string userId)
        {
            var now = DateTime.UtcNow;

            var affectedRows = await _unitOfWork.GetRepository<Advertisement>().GetQueryable()
                .Where(a => a.Id == adId && a.AppUserId == userId && !a.IsDeleted)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(a => a.IsDeleted, true)
                    .SetProperty(a => a.DeletedAt, now));

            if (affectedRows == 0)
                return AuthResponseDto.Failure("Unauthorized or Advertisement not found.");


            await _unitOfWork.GetRepository<AdComment>().GetQueryable()
                .Where(c => c.AdvertisementId == adId && !c.IsDeleted)
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.IsDeleted, true).SetProperty(c => c.DeletedAt, now));

            await _unitOfWork.GetRepository<AdLike>().GetQueryable()
                .Where(l => l.AdvertisementId == adId && !l.IsDeleted)
                .ExecuteUpdateAsync(s => s.SetProperty(l => l.IsDeleted, true).SetProperty(l => l.DeletedAt, now));

            await _unitOfWork.GetRepository<AdTargetAudience>().GetQueryable()
                .Where(ta => ta.AdvertisementId == adId && !ta.IsDeleted)
                .ExecuteUpdateAsync(s => s.SetProperty(ta => ta.IsDeleted, true).SetProperty(ta => ta.DeletedAt, now));

            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                AppUserId = userId,
                ActionType = ActivityAction.Delete,
                EntityType = ActivityEntity.Advertisement,
                EntityId = adId.ToString(),
                Timestamp = now
            });

            await _unitOfWork.CompleteAsync();

            await _notificationService.DeleteRelatedNotificationsAsync(adId.ToString(), NotificationType.AdLike, null);
            await _notificationService.DeleteRelatedNotificationsAsync(adId.ToString(), NotificationType.AdComment, null);
            return AuthResponseDto.Success("Advertisement and all associated data deleted successfully.");
        }


        public async Task<AdResponseDto?> GetAdByIdAsync(Guid adId, string userId)
        {
            var adDto = await _unitOfWork.GetRepository<Advertisement>().GetQueryable()
                .Where(a => a.Id == adId && !a.IsDeleted)
                .Select(a => new AdResponseDto
                {
                    Id = a.Id,
                    Title = a.Title,
                    Description = a.Description,
                    MediaUrl = a.MediaUrl,
                    Price = a.Price,
                    ActionUrl = a.ActionUrl,
                    ActionText = a.ActionText,
                    StartDate = a.StartDate,
                    EndDate = a.EndDate,
                    IsActive = a.IsActive,
                    IsPaid = a.IsPaid,
                    VideoDuration = a.VideoDuration,
                    ViewCount = a.ViewCount,
                    ClickCount = a.ClickCount,

                    SportTypeId = a.SportTypeId,
                    SportTypeName = a.SportType.Name,

                    TargetAudiences = a.TargetAudiences
                        .Where(ta => !ta.IsDeleted)
                        .Select(ta => ta.Audience)
                        .ToList(),

                    WatchedTime = a.UserProgress.Where(p => p.AppUserId == userId).Select(p => p.WatchedTime).FirstOrDefault(),
                    IsWatched = a.UserProgress.Any(p => p.AppUserId == userId && p.IsWatched),
                    VideoZoomScale = a.UserProgress.Where(p => p.AppUserId == userId).Select(p => p.VideoZoomScale).FirstOrDefault() == 0
                                     ? 1.0 : a.UserProgress.Where(p => p.AppUserId == userId).Select(p => p.VideoZoomScale).FirstOrDefault(),
                    LastWatchedAt = a.UserProgress.Where(p => p.AppUserId == userId).Select(p => (DateTime?)p.LastWatchedAt).FirstOrDefault(),

                    Author = new UserSummaryDto
                    {
                        UserId = a.AppUserId,
                        FullName = a.AppUser.Name.FirstName + " " + a.AppUser.Name.SecondName,
                        ProfilePictureUrl = a.AppUser.ProfilePicture,
                    },

                    LikesCount = a.Likes.Count(l => !l.IsDeleted),
                    CommentsCount = a.Comments.Count(c => !c.IsDeleted),
                    IsLikedByCurrentUser = a.Likes.Any(l => l.AppUserId == userId && !l.IsDeleted)
                }).FirstOrDefaultAsync();

            if (adDto != null)
                await IncrementAdClickCountAsync(adId, userId);

            return adDto;
        }


        public async Task IncrementAdViewCountAsync(Guid adId, string userId)
        {
            await _unitOfWork.GetRepository<Advertisement>().GetQueryable()
                .Where(a => a.Id == adId)
                .ExecuteUpdateAsync(s => s.SetProperty(a => a.ViewCount, a => a.ViewCount + 1));

            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                ActionType = ActivityAction.View,
                EntityType = ActivityEntity.Advertisement,
                EntityId = adId.ToString(),
                AppUserId = userId,
                AdditionalInfo = "Ad Link Viewed"
            });
            await _unitOfWork.CompleteAsync();
        }

        public async Task IncrementAdClickCountAsync(Guid adId, string userId)
        {
            await _unitOfWork.GetRepository<Advertisement>().GetQueryable()
                .Where(a => a.Id == adId)
                .ExecuteUpdateAsync(s => s.SetProperty(a => a.ClickCount, a => a.ClickCount + 1));

            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                ActionType = ActivityAction.Click,
                EntityType = ActivityEntity.Advertisement,
                EntityId = adId.ToString(),
                AppUserId = userId,
                AdditionalInfo = "Ad Link Clicked"
            });
            await _unitOfWork.CompleteAsync();
        }


        public async Task<PagedResultDto<AdResponseDto>> GetDiscoveryFeedAsync(string userId, int pageNumber = 1, int pageSize = 10)
        {
            var userProfile = await _unitOfWork.GetRepository<AppUser>().GetQueryable()
        .Where(u => u.Id == userId)
        .Select(u => new
        {

            SportIds = u.PlayerProfile != null ? new List<int> { (int)u.PlayerProfile.SportType } :
                   u.CoachProfile != null ? new List<int> { (int)u.CoachProfile.SportType } :
                   u.ScoutProfile != null ? new List<int> { (int)u.ScoutProfile.SportType } :
                   u.InstituteProfile != null ? new List<int> { (int)u.InstituteProfile.SportType } :
                   u.ClubProfile != null ? u.ClubProfile.ClubSportTypes.Select(cs => (int)cs.SportTypeId).ToList() :
                   new List<int>(),

            UserRole = u.PlayerProfile != null ? AudienceType.Player :
                   u.CoachProfile != null ? AudienceType.Coach :
                   u.ScoutProfile != null ? AudienceType.Scout :
                   u.ClubProfile != null ? AudienceType.Club :
                    u.InstituteProfile != null ? AudienceType.Institute :
                      AudienceType.Other
        }).FirstOrDefaultAsync();

            var query = _unitOfWork.GetRepository<Advertisement>().GetQueryable()
                .Where(a => a.IsActive && a.IsPaid && a.StartDate <= DateTime.UtcNow && a.EndDate > DateTime.UtcNow);

            // SportIds
            if (userProfile?.SportIds.Any() == true)
            {
                query = query.Where(a => userProfile.SportIds.Contains(a.SportTypeId));
            }

            // (Target Audience)
            query = query.Where(a => a.TargetAudiences.Any(ta => ta.Audience == userProfile.UserRole));

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(a => a.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(a => new AdResponseDto
                {
                    Id = a.Id,
                    Title = a.Title,
                    Description = a.Description,
                    MediaUrl = a.MediaUrl,
                    Price = a.Price,
                    ActionUrl = a.ActionUrl,
                    ActionText = a.ActionText,
                    StartDate = a.StartDate,
                    EndDate = a.EndDate,
                    IsActive = a.IsActive,
                    IsPaid = a.IsPaid,
                    VideoDuration = a.VideoDuration,
                    ViewCount = a.ViewCount,
                    ClickCount = a.ClickCount,

                    SportTypeId = a.SportTypeId,
                    SportTypeName = a.SportType.Name,

                    TargetAudiences = a.TargetAudiences
                        .Where(ta => !ta.IsDeleted)
                        .Select(ta => ta.Audience)
                        .ToList(),

                    WatchedTime = a.UserProgress.Where(p => p.AppUserId == userId).Select(p => p.WatchedTime).FirstOrDefault(),
                    IsWatched = a.UserProgress.Any(p => p.AppUserId == userId && p.IsWatched),
                    VideoZoomScale = a.UserProgress.Where(p => p.AppUserId == userId).Select(p => p.VideoZoomScale).FirstOrDefault() == 0
                                     ? 1.0 : a.UserProgress.Where(p => p.AppUserId == userId).Select(p => p.VideoZoomScale).FirstOrDefault(),
                    LastWatchedAt = a.UserProgress.Where(p => p.AppUserId == userId).Select(p => (DateTime?)p.LastWatchedAt).FirstOrDefault(),

                    Author = new UserSummaryDto
                    {
                        UserId = a.AppUserId,
                        FullName = a.AppUser.Name.FirstName + " " + a.AppUser.Name.SecondName,
                        ProfilePictureUrl = a.AppUser.ProfilePicture
                    },

                    LikesCount = a.Likes.Count(l => !l.IsDeleted),
                    CommentsCount = a.Comments.Count(c => !c.IsDeleted),
                    IsLikedByCurrentUser = a.Likes.Any(l => l.AppUserId == userId && !l.IsDeleted)
                }).ToListAsync();

            return new PagedResultDto<AdResponseDto> { Items = items, TotalCount = totalCount, PageNumber = pageNumber, PageSize = pageSize };
        }


        public async Task<AdDashboardDto> GetAdvertiserDashboardAsync(string userId, Guid? adId = null)
        {
            var query = _unitOfWork.GetRepository<Advertisement>().GetQueryable()
                .Where(a => a.AppUserId == userId);

            if (adId.HasValue)
            {
                query = query.Where(a => a.Id == adId.Value);
            }

            var adsStats = await query
                .Select(a => new
                {
                    a.ViewCount,
                    a.ClickCount,
                    TotalWatchTime = a.UserProgress.Sum(p => p.WatchedTime),
                    CompletionRate = a.UserProgress.Count() == 0 ? 0 :
                                     (double)a.UserProgress.Count(p => p.IsWatched) / a.UserProgress.Count() * 100
                }).ToListAsync();

            if (!adsStats.Any()) return new AdDashboardDto();

            return new AdDashboardDto
            {
                TotalAds = adsStats.Count,
                TotalViews = adsStats.Sum(s => s.ViewCount),
                TotalClicks = adsStats.Sum(s => s.ClickCount),
                AverageCompletionRate = adsStats.Average(s => s.CompletionRate),
                TotalEngagementSeconds = adsStats.Sum(s => s.TotalWatchTime)
            };
        }

        public async Task<AuthResponseDto> ToggleAdStatusAsync(Guid adId, string userId)
        {
            var ad = await _unitOfWork.GetRepository<Advertisement>().GetByIdAsync(adId);
            if (ad == null || ad.AppUserId != userId) return AuthResponseDto.Failure("Ad not found or unauthorized.");

            if (!ad.IsPaid && !ad.IsActive)
                return AuthResponseDto.Failure("Ad must be paid before activation.");

            ad.IsActive = !ad.IsActive;
            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                ActionType = ad.IsActive ? ActivityAction.Activate : ActivityAction.Deactivate,
                EntityType = ActivityEntity.Advertisement,
                EntityId = adId.ToString(),
                AppUserId = userId
            });

            await _unitOfWork.CompleteAsync();
            return AuthResponseDto.Success($"Ad is now {(ad.IsActive ? "Active" : "Inactive")}");
        }

        public async Task<PagedResultDto<AdResponseDto>> GetUserAdsAsync(string userId,
                        bool? isActive = null,
                        string? searchTerm = null,
                        int? sportTypeId = null,
                        int pageNumber = 1,
                        int pageSize = 10)
        {
            var query = _unitOfWork.GetRepository<Advertisement>().GetQueryable()
                .Where(a => a.AppUserId == userId);

            if (isActive.HasValue)
            {
                query = query.Where(a => a.IsActive == isActive.Value);
            }


            if (!string.IsNullOrWhiteSpace(searchTerm) || (sportTypeId.HasValue && sportTypeId > 0))
            {
                var logInfo = $"Search Ads - Term: {searchTerm ?? "None"}, SportId: {sportTypeId ?? 0}";
                await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
                {
                    AppUserId = userId,
                    ActionType = ActivityAction.Search,
                    EntityType = ActivityEntity.Advertisement,
                    AdditionalInfo = logInfo
                });
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim().ToLower();
                query = query.Where(a => a.Title.ToLower().Contains(searchTerm) ||
                                       a.Description.ToLower().Contains(searchTerm));
            }

            if (sportTypeId.HasValue && sportTypeId > 0)
            {
                query = query.Where(a => a.SportTypeId == sportTypeId.Value);
            }


            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(a => a.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(a => new AdResponseDto
                {
                    Id = a.Id,
                    Title = a.Title,
                    Description = a.Description,
                    MediaUrl = a.MediaUrl,
                    Price = a.Price,
                    ActionUrl = a.ActionUrl,
                    ActionText = a.ActionText,
                    StartDate = a.StartDate,
                    EndDate = a.EndDate,
                    IsActive = a.IsActive,
                    IsPaid = a.IsPaid,
                    VideoDuration = a.VideoDuration,
                    ViewCount = a.ViewCount,
                    ClickCount = a.ClickCount,

                    SportTypeId = a.SportTypeId,
                    SportTypeName = a.SportType.Name,

                    TargetAudiences = a.TargetAudiences
                        .Where(ta => !ta.IsDeleted)
                        .Select(ta => ta.Audience)
                        .ToList(),

                    WatchedTime = a.UserProgress.Where(p => p.AppUserId == userId).Select(p => p.WatchedTime).FirstOrDefault(),
                    IsWatched = a.UserProgress.Any(p => p.AppUserId == userId && p.IsWatched),
                    VideoZoomScale = a.UserProgress.Where(p => p.AppUserId == userId).Select(p => p.VideoZoomScale).FirstOrDefault() == 0
                                     ? 1.0 : a.UserProgress.Where(p => p.AppUserId == userId).Select(p => p.VideoZoomScale).FirstOrDefault(),
                    LastWatchedAt = a.UserProgress.Where(p => p.AppUserId == userId).Select(p => (DateTime?)p.LastWatchedAt).FirstOrDefault(),

                    LikesCount = a.Likes.Count(l => !l.IsDeleted),
                    CommentsCount = a.Comments.Count(c => !c.IsDeleted),
                    IsLikedByCurrentUser = a.Likes.Any(l => l.AppUserId == userId && !l.IsDeleted)
                }).ToListAsync();

            await _unitOfWork.CompleteAsync();

            return new PagedResultDto<AdResponseDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }



        // ---  (Likes & Comments) ---

        public async Task<AuthResponseDto> ToggleLikeAsync(Guid adId, string userId)
        {
            // Fetch the ad to ensure it exists and to get the author for notification
            var ad = await _unitOfWork.GetRepository<Advertisement>().GetQueryable()
               .AsNoTracking()
               .FirstOrDefaultAsync(a => a.Id == adId);

            if (ad == null) return AuthResponseDto.Failure("Advertisement not found.");

            var existingLike = await _unitOfWork.GetRepository<AdLike>().GetQueryable()
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(l => l.AdvertisementId == adId && l.AppUserId == userId);

            string message;
            ActivityAction action;

            if (existingLike != null)
            {
                existingLike.IsDeleted = !existingLike.IsDeleted;
                existingLike.UpdatedAt = DateTime.UtcNow;
                existingLike.DeletedAt = existingLike.IsDeleted ? DateTime.UtcNow : null;

                message = existingLike.IsDeleted ? "Like removed." : "Ad liked!";
                action = existingLike.IsDeleted ? ActivityAction.Unlike : ActivityAction.Like;
                _unitOfWork.GetRepository<AdLike>().Update(existingLike);
            }
            else
            {
                await _unitOfWork.GetRepository<AdLike>().AddAsync(new AdLike
                {
                    AdvertisementId = adId,
                    AppUserId = userId
                });
                message = "Ad liked!";
                action = ActivityAction.Like;
            }

            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                AppUserId = userId,
                ActionType = action,
                EntityType = ActivityEntity.Advertisement,
                EntityId = adId.ToString()
            });

            var result = await _unitOfWork.CompleteAsync();

            if (result > 0 && action == ActivityAction.Like && ad.AppUserId != userId)
            {
                await _notificationService.SendNotificationAsync(
                    receiverIds: new List<string> { ad.AppUserId },  
                    senderId: userId,                                
                    title: "New Ad Like",
                    body: "Someone liked your advertisement.",
                    type: NotificationType.AdLike,               
                    relatedEntityId: adId.ToString()                    
                );
            }
            else if (result > 0 && action == ActivityAction.Unlike && ad.AppUserId != userId)
            {
                await _notificationService.DeleteRelatedNotificationsAsync(adId.ToString(), NotificationType.AdLike, userId);
            }

            return AuthResponseDto.Success(message);
        }

        public async Task<AuthResponseDto> AddCommentAsync(Guid adId, string userId, string text)
        {
            // Fetch the ad to ensure it exists and to get the author for notification
            var ad = await _unitOfWork.GetRepository<Advertisement>().GetQueryable()
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == adId);

            if (ad == null) return AuthResponseDto.Failure("Advertisement not found.");

            var comment = new AdComment { AdvertisementId = adId, AppUserId = userId, Text = text };
            await _unitOfWork.GetRepository<AdComment>().AddAsync(comment);

            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                AppUserId = userId,
                ActionType = ActivityAction.Comment,
                EntityType = ActivityEntity.Advertisement,
                EntityId = comment.Id.ToString(),
                ParentEntityId = adId.ToString(),
                AdditionalInfo = text
            });

            var result= await _unitOfWork.CompleteAsync();

            if (result > 0 && ad.AppUserId != userId)
            {
                await _notificationService.SendNotificationAsync(
                    receiverIds: new List<string> { ad.AppUserId }, 
                    senderId: userId,                               
                    title: "New Ad Comment",
                    body: "Someone commented on your advertisement.",
                    type: NotificationType.AdComment,               
                    relatedEntityId: adId.ToString()
                );
            }
            return AuthResponseDto.Success("Comment added.");
        }


        public async Task<AuthResponseDto> UpdateCommentAsync(Guid commentId, string userId, CommentFormDto model)
        {
            var comment = await _unitOfWork.GetRepository<AdComment>().GetByIdAsync(commentId);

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
                ParentEntityId = comment.AdvertisementId.ToString(),
                AdditionalInfo = model.Text,
                Timestamp = DateTime.UtcNow
            });

            var result = await _unitOfWork.CompleteAsync();
            return result > 0 ? AuthResponseDto.Success("Comment updated.") : AuthResponseDto.Failure("Comment update failed.");
        }


        public async Task<AuthResponseDto> DeleteCommentAsync(Guid commentId, string userId)
        {
            var comment = await _unitOfWork.GetRepository<AdComment>().GetByIdAsync(commentId);
            if (comment == null || comment.AppUserId != userId) return AuthResponseDto.Failure("Unauthorized.");

            comment.IsDeleted = true;
            comment.DeletedAt = DateTime.UtcNow;

            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                AppUserId = userId,
                ActionType = ActivityAction.Delete,
                EntityType = ActivityEntity.Comment,
                EntityId = commentId.ToString(),
                ParentEntityId = comment.AdvertisementId.ToString()
            });

           var result = await _unitOfWork.CompleteAsync();

            if (result > 0)
            {
                // 👇 السطر السحري: مسح إشعار الكومنت من عند صاحب الإعلان
                await _notificationService.DeleteRelatedNotificationsAsync(comment.AdvertisementId.ToString(), NotificationType.AdComment, userId);

            }
            return AuthResponseDto.Success("Comment deleted successfully.");
        }

        // --- (Paged Queries) ---

        public async Task<PagedResultDto<AdCommentResponseDto>> GetAdCommentsPagedAsync(Guid adId, int pageNumber = 1, int pageSize = 10)
        {
            var query = _unitOfWork.GetRepository<AdComment>().GetQueryable()
                .Where(c => c.AdvertisementId == adId && !c.IsDeleted);

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip((pageNumber - 1) * pageSize).Take(pageSize)
                .Select(c => new AdCommentResponseDto
                {
                    CommentId = c.Id,
                    Text = c.Text,
                    UserId = c.AppUserId,
                    FullName = c.AppUser.Name.FirstName + " " + c.AppUser.Name.SecondName,
                    ProfilePictureUrl = c.AppUser.ProfilePicture,
                    CreatedAt = c.CreatedAt
                }).ToListAsync();

            return new PagedResultDto<AdCommentResponseDto> { Items = items, TotalCount = totalCount, PageNumber = pageNumber, PageSize = pageSize };
        }

        public async Task<PagedResultDto<AdLikerResponseDto>> GetAdLikesPagedAsync(Guid adId, int pageNumber = 1, int pageSize = 10)
        {
            var query = _unitOfWork.GetRepository<AdLike>().GetQueryable()
                .Where(l => l.AdvertisementId == adId && !l.IsDeleted);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(l => l.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(l => new AdLikerResponseDto
                {
                    UserId = l.AppUserId,
                    FullName = l.AppUser.Name.FirstName + " " + l.AppUser.Name.SecondName,
                    ProfilePictureUrl = l.AppUser.ProfilePicture,
                    CreatedAt = l.CreatedAt
                }).ToListAsync();

            return new PagedResultDto<AdLikerResponseDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }


        // AdProgressAsync
        public async Task<AuthResponseDto> UpdateAdProgressAsync(Guid adId, ProgressUpdateDto dto, string userId)
        {
            var adExists = await _unitOfWork.GetRepository<Advertisement>().GetQueryable()
                .AnyAsync(a => a.Id == adId && !a.IsDeleted);

            if (!adExists)
                return AuthResponseDto.Failure("Advertisement not found.");

            await IncrementAdViewCountAsync(adId, userId);

            var progressRepo = _unitOfWork.GetRepository<UserAdProgress>();
            var progress = await progressRepo.GetQueryable()
                .FirstOrDefaultAsync(p => p.AdvertisementId == adId && p.AppUserId == userId);

            bool isFirstTimeCompleting = false;

            if (progress == null)
            {
                progress = new UserAdProgress
                {
                    AdvertisementId = adId,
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
                    EntityType = ActivityEntity.Advertisement,
                    EntityId = adId.ToString(),
                    AppUserId = userId,
                    AdditionalInfo = "Ad video watched completely."
                });
            }

            var result = await _unitOfWork.CompleteAsync();
            return result > 0 ? AuthResponseDto.Success("Progress updated.") : AuthResponseDto.Failure("Error saving progress.");
        }

    }
}
