using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SportsInBLL.DTOs.Profile_DTOs;
using SportsInBLL.DTOs.Shared;
using SportsInBLL.Interfaces;
using SportsInDAL.Data.Entities.Enums;
using SportsInDAL.Data.Entities.Enums.Notifications;
using SportsInDAL.Data.Entities.Profile;
using SportsInDAL.Repositories;

namespace SportsInBLL.Services
{
    /// <summary>
    /// Service implementation for managing user relationships (Follows and Connections).
    /// Uses Unit of Work and Repository patterns for data access.
    /// </summary>
    public class SocialService : ISocialService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<SocialService> _logger;
        private readonly INotificationService _notificationService;
        private readonly IRecommendationService _recommendationService;

        public SocialService(IUnitOfWork unitOfWork, INotificationService notificationService, IRecommendationService recommendationService, ILogger<SocialService> logger)
        {
            _unitOfWork = unitOfWork;
            _notificationService = notificationService;
            _recommendationService = recommendationService;
            _logger = logger;
        }

        public async Task<PagedResultDto<UserConnectionDto>> GetAllConnectionsRequestsAsync(string userId, int pageNumber, int pageSize)
        {
            try
            {
                var query = _unitOfWork.GetRepository<UserConnection>().GetQueryable()
                    .AsNoTracking()
                    .Where(c => c.ReceiverId == userId && c.Status == "Pending");

                var totalCount = await query.CountAsync();

                var pendingRequests = await query
                    .OrderByDescending(c => c.ActionDate)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(c => new UserConnectionDto
                    {
                        Id = c.SenderId,
                        FullName = c.Sender.Name != null ? c.Sender.Name.FirstName + " " + c.Sender.Name.SecondName : "Unknown User",
                        ProfilePictureUrl = c.Sender.ProfilePicture
                    })
                    .ToListAsync();

                return new PagedResultDto<UserConnectionDto>
                {
                    Items = pendingRequests,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching pending connection requests for user: {UserId}", userId);
                return new PagedResultDto<UserConnectionDto> { PageNumber = pageNumber, PageSize = pageSize };
            }
        }
        #region Follow Logic

        /// <summary>
        /// Toggles the follow status between two users. 
        /// Returns true if the operation succeeded, false otherwise.
        /// </summary>
        public async Task<bool> ToggleFollowAsync(string observerId, string targetId)
        {
            try
            {
                // Business Rule: Users cannot follow themselves
                if (observerId == targetId) return false;

                var existingFollow = await _unitOfWork.GetRepository<UserFollower>().GetQueryable()
                    .FirstOrDefaultAsync(f => f.ObserverId == observerId && f.TargetId == targetId);

                if (existingFollow != null)
                {
                    // Action: Unfollow
                    _unitOfWork.GetRepository<UserFollower>().Delete(existingFollow);
                    var success = await _unitOfWork.CompleteAsync() > 0;

                    if (success)
                    {
                        await _notificationService.DeleteRelatedNotificationsAsync(observerId, NotificationType.Follow, observerId);
                        // نبلغ جورس يمسح الـ Follow ده
                        await _recommendationService.DeleteFeedbackAsync("Follow", observerId, targetId, ActivityEntity.profile);
                    }
                    return success;
                }

                var newFollow = new UserFollower
                {
                    ObserverId = observerId,
                    TargetId = targetId,
                    CreatedAt = DateTime.UtcNow
                };
                await _unitOfWork.GetRepository<UserFollower>().AddAsync(newFollow);
                // Follow
                // ... إضافة الـ newFollow ...
                var result = await _unitOfWork.CompleteAsync() > 0;

                if (result)
                {
                    await _recommendationService.SendFeedbackAsync("Follow", observerId, targetId, ActivityEntity.profile, ActivityAction.Follow);
                }

                // await _unitOfWork.GetRepository<UserFollower>().AddAsync(newFollow);

                // var saved = await _unitOfWork.CompleteAsync() > 0;

                //Send notification after successful follow
                if (result)
                {
                    await _notificationService.SendNotificationAsync(
                        receiverIds: new List<string> { targetId }, // Sends to the user being followed
                        senderId: observerId,                       // Sender is the user who clicked follow
                        title: "New Follower",
                        body: "Someone just started following you.",
                        type: NotificationType.Follow,
                        relatedEntityId: observerId                 // Sender's ID so the mobile app can navigate to their profile
                    );
                }
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to toggle follow. Observer: {ObserverId}, Target: {TargetId}", observerId, targetId);
                return false;
            }
        }

        #endregion

        #region Connection Logic

        /// <summary>
        /// Sends a connection request to another user.
        /// Returns true if request was sent successfully.
        /// </summary>
        public async Task<bool> SendConnectionRequestAsync(string senderId, string receiverId)
        {
            try
            {
                if (senderId == receiverId) return false;

                // Check for existing requests in either direction
                var existing = await _unitOfWork.GetRepository<UserConnection>().GetQueryable()
                    .AnyAsync(c => (c.SenderId == senderId && c.ReceiverId == receiverId) ||
                                   (c.SenderId == receiverId && c.ReceiverId == senderId));

                if (existing) return false;

                var request = new UserConnection
                {
                    SenderId = senderId,
                    ReceiverId = receiverId,
                    Status = "Pending",
                    ActionDate = DateTime.UtcNow
                };

                await _unitOfWork.GetRepository<UserConnection>().AddAsync(request);

                var saved = await _unitOfWork.CompleteAsync() > 0;

                if (saved)
                {
                    await _notificationService.SendNotificationAsync(
                        receiverIds: new List<string> { receiverId }, // Sends to the receiver
                        senderId: senderId,                           // Sender
                        title: "New Connection Request",
                        body: "You have a new connection request pending.",
                        type: NotificationType.ConnectionRequest,
                        relatedEntityId: senderId
                    );
                }

                return saved;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send connection request. Sender: {SenderId}, Receiver: {ReceiverId}", senderId, receiverId);
                return false;
            }
        }

        /// <summary>
        /// Responds to a pending connection request (Accepted/Rejected).
        /// </summary>
        public async Task<bool> RespondToConnectionRequestAsync(string userId, string senderId, string status)
        {
            try
            {
                var request = await _unitOfWork.GetRepository<UserConnection>().GetQueryable()
                    .FirstOrDefaultAsync(c => c.SenderId == senderId && c.ReceiverId == userId && c.Status == "Pending");

                if (request == null) return false;

                if (status == "Accepted")
                {
                    request.Status = "Accepted";
                    request.ActionDate = DateTime.UtcNow;
                    _unitOfWork.GetRepository<UserConnection>().Update(request);
                }
                else if (status == "Rejected")
                {
                    _unitOfWork.GetRepository<UserConnection>().Delete(request);

                   
                }
                else
                {
                    return false;
                }
                var success = await _unitOfWork.CompleteAsync() > 0;

                // لو الحفظ نجح والحالة كانت قبول، نبلغ جورس
                if (success && status == "Accepted")
                {
                    await _recommendationService.SendFeedbackAsync("Connect", userId, senderId, ActivityEntity.profile, ActivityAction.Connect);
                    await _recommendationService.SendFeedbackAsync("Connect", senderId, userId, ActivityEntity.profile, ActivityAction.Connect);
                }

                if (success)
                {
                    //var saved = await _unitOfWork.CompleteAsync() > 0;
                    // Send notification ONLY if the request is accepted
                    if (status == "Accepted")
                    {
                        await _notificationService.SendNotificationAsync(
                            receiverIds: new List<string> { senderId }, // The notification goes back to the original sender
                            senderId: userId,                           // The user who accepted is the sender of this notification
                            title: "Request Accepted",
                            body: "Your connection request was accepted. You are now connected!",
                            type: NotificationType.ConnectionAccepted,
                            relatedEntityId: userId
                        );
                        await _notificationService.DeleteRelatedNotificationsAsync(senderId, NotificationType.ConnectionRequest, senderId);
                    }

                    else if (status == "Rejected")
                    {
                        await _notificationService.DeleteRelatedNotificationsAsync(senderId, NotificationType.ConnectionRequest, senderId);
                    }
                }

                return success;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to respond to connection request. User: {UserId}, Sender: {SenderId}, Status: {Status}", userId, senderId, status);
                return false;
            }
        }

        /// <summary>
        /// Removes an existing connection between two users.
        /// </summary>
        public async Task<bool> RemoveConnectionAsync(string userId, string targetId)
        {
            try
            {
                var connection = await _unitOfWork.GetRepository<UserConnection>().GetQueryable()
                    .FirstOrDefaultAsync(c => (c.SenderId == userId && c.ReceiverId == targetId) ||
                                              (c.SenderId == targetId && c.ReceiverId == userId));

                if (connection == null) return false;

                _unitOfWork.GetRepository<UserConnection>().Delete(connection);
                var success = await _unitOfWork.CompleteAsync() > 0;

                if (success)
                {
                    await _recommendationService.DeleteFeedbackAsync("Connect", userId, targetId, ActivityEntity.profile);
                    await _recommendationService.DeleteFeedbackAsync("Connect", targetId, userId, ActivityEntity.profile);

                    //Remove both ConnectionAccepted and ConnectionRequest notifications for both users
                    await _notificationService.DeleteRelatedNotificationsAsync(userId, NotificationType.ConnectionAccepted, userId);
                    await _notificationService.DeleteRelatedNotificationsAsync(targetId, NotificationType.ConnectionAccepted, targetId);
                    await _notificationService.DeleteRelatedNotificationsAsync(userId, NotificationType.ConnectionRequest, userId);
                    await _notificationService.DeleteRelatedNotificationsAsync(targetId, NotificationType.ConnectionRequest, targetId);
                }
                return success;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to remove connection. User: {UserId}, Target: {TargetId}", userId, targetId);
                return false;
            }
        }

        #endregion

        #region Profile Lists Logic (Followers, Following, Connections)

        public async Task<PagedResultDto<SocialUserListItemDto>> GetFollowersAsync(string userId, string currentUserId, int pageNumber, int pageSize)
        {
            try
            {
                var query = _unitOfWork.GetRepository<UserFollower>().GetQueryable()
                    .AsNoTracking()
                    .Where(f => f.TargetId == userId);

                var totalCount = await query.CountAsync();

                var items = await query
                    .OrderByDescending(f => f.CreatedAt)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(f => f.Observer)
                    .Select(u => new SocialUserListItemDto
                    {
                        UserId = u.Id,
                        FullName = u.Name != null ? u.Name.FirstName + " " + u.Name.SecondName : "Unknown",
                        ProfilePictureUrl = u.ProfilePicture,
                        UserType = u.PlayerProfile != null ? "Player" :
                                   u.CoachProfile != null ? "Coach" :
                                   u.ClubProfile != null ? "Club" :
                                   u.ScoutProfile != null ? "Scout" :
                                   u.InstituteProfile != null ? "Institute" : "User",

                    })
                    .ToListAsync();

                var finalItems = await AttachSocialFlagsAsync(items, currentUserId);

                return new PagedResultDto<SocialUserListItemDto> { Items = finalItems, TotalCount = totalCount, PageNumber = pageNumber, PageSize = pageSize };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching followers for user: {UserId}", userId);
                return new PagedResultDto<SocialUserListItemDto> { PageNumber = pageNumber, PageSize = pageSize };
            }
        }

        public async Task<PagedResultDto<SocialUserListItemDto>> GetFollowingAsync(string userId, string currentUserId, int pageNumber, int pageSize)
        {
            try
            {
                var query = _unitOfWork.GetRepository<UserFollower>().GetQueryable()
                    .AsNoTracking()
                    .Where(f => f.ObserverId == userId);

                var totalCount = await query.CountAsync();

                var items = await query
                    .OrderByDescending(f => f.CreatedAt)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(f => f.Target)
                    .Select(u => new SocialUserListItemDto
                    {
                        UserId = u.Id,
                        FullName = u.Name != null ? u.Name.FirstName + " " + u.Name.SecondName : "Unknown",
                        ProfilePictureUrl = u.ProfilePicture,
                        UserType = u.PlayerProfile != null ? "Player" :
                                   u.CoachProfile != null ? "Coach" :
                                   u.ClubProfile != null ? "Club" :
                                   u.ScoutProfile != null ? "Scout" :
                                   u.InstituteProfile != null ? "Institute" : "User",

                    })
                    .ToListAsync();

                var finalItems = await AttachSocialFlagsAsync(items, currentUserId);

                return new PagedResultDto<SocialUserListItemDto> { Items = finalItems, TotalCount = totalCount, PageNumber = pageNumber, PageSize = pageSize };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching following for user: {UserId}", userId);
                return new PagedResultDto<SocialUserListItemDto> { PageNumber = pageNumber, PageSize = pageSize };
            }
        }

        public async Task<PagedResultDto<SocialUserListItemDto>> GetConnectionsAsync(string userId, string currentUserId, int pageNumber, int pageSize)
        {
            try
            {
                var query = _unitOfWork.GetRepository<UserConnection>().GetQueryable()
                    .AsNoTracking()
                    .Where(c => c.Status == "Accepted" && (c.SenderId == userId || c.ReceiverId == userId));

                var totalCount = await query.CountAsync();

                // Determine whether to return the Sender or Receiver based on the Target ID
                var items = await query
                    .OrderByDescending(c => c.ActionDate)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(c => c.SenderId == userId ? c.Receiver : c.Sender)
                    .Select(u => new SocialUserListItemDto
                    {
                        UserId = u.Id,
                        FullName = u.Name != null ? u.Name.FirstName + " " + u.Name.SecondName : "Unknown",
                        ProfilePictureUrl = u.ProfilePicture,
                        UserType = u.PlayerProfile != null ? "Player" :
                                   u.CoachProfile != null ? "Coach" :
                                   u.ClubProfile != null ? "Club" :
                                   u.ScoutProfile != null ? "Scout" :
                                   u.InstituteProfile != null ? "Institute" : "User",

                    })
                    .ToListAsync();

                var finalItems = await AttachSocialFlagsAsync(items, currentUserId);

                return new PagedResultDto<SocialUserListItemDto> { Items = finalItems, TotalCount = totalCount, PageNumber = pageNumber, PageSize = pageSize };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching connections for user: {UserId}", userId);
                return new PagedResultDto<SocialUserListItemDto> { PageNumber = pageNumber, PageSize = pageSize };
            }
        }


        private async Task<List<SocialUserListItemDto>> AttachSocialFlagsAsync(List<SocialUserListItemDto> items, string currentUserId)
        {
            if (!items.Any()) return items;

            var userIds = items.Select(i => i.UserId).ToList();

            // 1. Fetch Follows in one quick query (Index Scan)
            var myFollows = await _unitOfWork.GetRepository<UserFollower>().GetQueryable()
                .Where(f => f.ObserverId == currentUserId && userIds.Contains(f.TargetId))
                .Select(f => f.TargetId)
                .ToListAsync();

            // 2. Fetch Connections in one quick query (Index Scan)
            var myConnections = await _unitOfWork.GetRepository<UserConnection>().GetQueryable()
                .Where(c => (c.SenderId == currentUserId && userIds.Contains(c.ReceiverId)) ||
                            (c.ReceiverId == currentUserId && userIds.Contains(c.SenderId)))
                .Select(c => new { c.SenderId, c.ReceiverId, c.Status }) // Projection here too!
                .ToListAsync();

            // 3. Attach data in memory
            foreach (var item in items)
            {
                item.IsFollowedByMe = myFollows.Contains(item.UserId);

                var conn = myConnections.FirstOrDefault(c => c.SenderId == item.UserId || c.ReceiverId == item.UserId);
                if (conn != null)
                {
                    if (conn.Status == "Accepted") item.ConnectionStatus = "Accepted";
                    else if (conn.SenderId == currentUserId) item.ConnectionStatus = "Pending_Sent";
                    else item.ConnectionStatus = "Pending_Received";
                }
            }

            return items;
        }

        #endregion
    }
}