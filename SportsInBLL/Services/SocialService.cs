using Microsoft.EntityFrameworkCore;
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
        private readonly INotificationService _notificationService;
        private readonly IRecommendationService _recommendationService;

        public SocialService(IUnitOfWork unitOfWork, INotificationService notificationService, IRecommendationService recommendationService)
        {
            _unitOfWork = unitOfWork;
            _notificationService = notificationService;
            _recommendationService = recommendationService;
        }

        public async Task<PagedResultDto<UserConnectionDto>> GetAllConnectionsRequestsAsync(string userId, int pageNumber, int pageSize)
        {
            var pendingRequests = await _unitOfWork.GetRepository<UserConnection>().GetQueryable()
                 .Where(c => c.ReceiverId == userId && c.Status == "Pending")
                 .Select(c => new UserConnectionDto
                 {
                     Id = c.SenderId,
                     FullName = c.Sender.Name.FirstName + " " + c.Sender.Name.SecondName,
                     ProfilePictureUrl = c.Sender.ProfilePicture
                 })
                 .ToListAsync();
            return new PagedResultDto<UserConnectionDto>
            {
                Items = pendingRequests,
                TotalCount = pendingRequests.Count,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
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
            catch (Exception)
            {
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
            catch (Exception)
            {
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

                //var saved = await _unitOfWork.CompleteAsync() > 0;
                // Send notification ONLY if the request is accepted
                if (success && status == "Accepted")
                {
                    await _notificationService.SendNotificationAsync(
                        receiverIds: new List<string> { senderId }, // The notification goes back to the original sender
                        senderId: userId,                           // The user who accepted is the sender of this notification
                        title: "Request Accepted",
                        body: "Your connection request was accepted. You are now connected!",
                        type: NotificationType.ConnectionAccepted,
                        relatedEntityId: userId
                    );
                }

                return success;
            }
            catch (Exception)
            {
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
                }
                return success;
            }
            catch (Exception)
            {
                return false;
            }
        }

        #endregion
    }
}