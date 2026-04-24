using FirebaseAdmin.Messaging;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SportsInBLL.DTOs.Notifications;
using SportsInBLL.DTOs.Shared;
using SportsInBLL.Hubs;
using SportsInBLL.Interfaces;
using SportsInDAL.Data.Entities;
using SportsInDAL.Data.Entities.Enums.Notifications;
using SportsInDAL.Data.Entities.Notifications;
using SportsInDAL.Repositories;
using SportsInDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Notification = SportsInDAL.Data.Entities.Notifications.Notification;

namespace SportsInBLL.Services
{
    /// <summary>
    /// Enterprise-Level Notification Service integrating DB Persistence, SignalR (In-App), and Firebase (Push).
    /// </summary>
    public class NotificationService : INotificationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(
            IUnitOfWork unitOfWork,
            IHubContext<NotificationHub> hubContext,
            ILogger<NotificationService> logger)
        {
            _unitOfWork = unitOfWork;
            _hubContext = hubContext;
            _logger = logger;
        }

        // --- 1. Send Notification (SignalR + FCM) ---
        public async Task<bool> SendNotificationAsync(
            List<string> receiverIds,
            string? senderId,
            string title,
            string body,
            NotificationType type,
            string? relatedEntityId)
        {
            try
            {
                if (receiverIds == null || !receiverIds.Any()) return false;

                var uniqueReceiverIds = receiverIds.Distinct().ToList();
                var notifications = new List<Notification>();

                // Determine if this notification requires user action (e.g., Accept/Reject)
                bool requiresAction = type == NotificationType.ConnectionRequest;
                string? actionStatus = requiresAction ? "Pending" : null;

                // 1. Prepare Entities for DB insertion
                foreach (var receiverId in uniqueReceiverIds)
                {
                    if (receiverId == senderId) continue; // Prevent self-notification

                    notifications.Add(new Notification
                    {
                        AppUserId = receiverId,
                        SenderId = senderId,
                        Title = title,
                        Body = body,
                        Type = type,
                        RelatedEntityId = relatedEntityId,
                        RequiresAction = requiresAction,
                        ActionStatus = actionStatus,
                        CreatedAt = DateTime.UtcNow,
                        IsRead = false,
                        IsDeleted = false
                    });
                }

                var sender = !string.IsNullOrEmpty(senderId) ? await _unitOfWork.GetRepository<AppUser>().GetByIdAsync(senderId) : null;

                if (!notifications.Any()) return true;

                // 2. Save to Database
                var repo = _unitOfWork.GetRepository<Notification>();
                foreach (var notif in notifications)
                {
                    await repo.AddAsync(notif);
                }

                var saved = await _unitOfWork.CompleteAsync() > 0;

                if (saved)
                {
                    // 3. Broadcast via SignalR & FCM
                    await BroadcastNotificationsAsync(notifications, sender);
                }

                return saved;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while sending notification. Type: {Type}", type);
                return false;
            }
        }

        // --- 2. Delete/Revoke Notifications (E.g., Unlike, Delete Post/Course) ---
        public async Task<bool> DeleteRelatedNotificationsAsync(string relatedEntityId, NotificationType type, string? senderId = null)
        {
            try
            {
                var query = _unitOfWork.GetRepository<Notification>().GetQueryable()
                    .Where(n => n.RelatedEntityId == relatedEntityId && n.Type == type && !n.IsDeleted);
               
                if (!string.IsNullOrEmpty(senderId))
                {
                    query = query.Where(n => n.SenderId == senderId);
                    if (query == null) return false;
                }

                // High-performance bulk soft-delete using EF Core 7+ ExecuteUpdateAsync
                await query.ExecuteUpdateAsync(s => s.SetProperty(n => n.IsDeleted, true));

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting related notifications for Entity: {EntityId}", relatedEntityId);
                return false;
            }
        }

        // --- 3. Retrieve Notifications (For Mobile App) ---
        public async Task<PagedResultDto<NotificationDto>> GetUserNotificationsAsync(string userId, string? category = null, int pageNumber = 1, int pageSize = 20)
        {
            try
            {
                // Exclude soft-deleted notifications
                var query = _unitOfWork.GetRepository<Notification>().GetQueryable()
                    .Where(n => n.AppUserId == userId && !n.IsDeleted);

                // Apply filtering based on Mobile UI Tabs
                if (!string.IsNullOrWhiteSpace(category))
                {
                    var lowerCategory = category.ToLower();

                    if (lowerCategory == "requests")
                    {
                        query = query.Where(n => n.Type == NotificationType.ConnectionRequest ||
                                                 n.Type == NotificationType.ConnectionAccepted ||
                                                 n.Type == NotificationType.Follow ||
                                                 n.Type == NotificationType.GroupInvitation);
                    }
                    else if (lowerCategory == "reactions")
                    {
                        query = query.Where(n => n.Type == NotificationType.PostLike ||
                                                 n.Type == NotificationType.PostComment);
                    }
                    else if (lowerCategory == "opportunities")
                    {
                        query = query.Where(n => n.Type == NotificationType.OpportunityNew ||
                                                 n.Type == NotificationType.OpportunityApplied ||
                                                 n.Type == NotificationType.OpportunityAccepted ||
                                                 n.Type == NotificationType.OpportunityRejected);
                    }
                    // NEW: Courses Category
                    else if (lowerCategory == "courses")
                    {
                        query = query.Where(n => n.Type == NotificationType.CoursePublished ||
                                                 n.Type == NotificationType.CoursePurchased ||
                                                 n.Type == NotificationType.CourseLessonAdded);
                    }
                    // NEW: Analysis Category
                    else if (lowerCategory == "analysis")
                    {
                        query = query.Where(n => n.Type == NotificationType.AnalysisCompleted ||
                                                 n.Type == NotificationType.AnalysisFailed);
                    }
                    else if (lowerCategory == "recent")
                    {
                        var past24Hours = DateTime.UtcNow.AddDays(-1);
                        query = query.Where(n => n.CreatedAt >= past24Hours);
                    }
                }

                var totalCount = await query.CountAsync();

                var items = await query
                    .OrderByDescending(n => n.CreatedAt)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(n => new NotificationDto
                    {
                        Id = n.Id,
                        Title = n.Title,
                        Body = n.Body,
                        Type = n.Type.ToString(),
                        RelatedEntityId = n.RelatedEntityId,
                        IsRead = n.IsRead,
                        CreatedAt = n.CreatedAt,
                        SenderId = n.SenderId,
                        SenderName = n.Sender != null ? $"{n.Sender.Name.FirstName} {n.Sender.Name.SecondName}" : "System",
                        SenderImage = n.Sender != null ? n.Sender.ProfilePicture : null,
                        RequiresAction = n.RequiresAction,
                        ActionStatus = n.ActionStatus
                    })
                    .ToListAsync();

                return new PagedResultDto<NotificationDto>
                {
                    Items = items,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving notifications for User: {UserId}", userId);
                return new PagedResultDto<NotificationDto> { Items = new List<NotificationDto>(), PageNumber = pageNumber, PageSize = pageSize };
            }
        }

        public async Task<bool> MarkAsReadAsync(Guid notificationId, string userId)
        {
            try
            {
                // High-performance bulk update for a single record
                var updated = await _unitOfWork.GetRepository<Notification>().GetQueryable()
                    .Where(n => n.Id == notificationId && n.AppUserId == userId && !n.IsRead)
                    .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));

                return updated > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking notification {NotificationId} as read", notificationId);
                return false;
            }
        }

        public async Task<bool> MarkAllAsReadAsync(string userId)
        {
            try
            {
                await _unitOfWork.GetRepository<Notification>().GetQueryable()
                    .Where(n => n.AppUserId == userId && !n.IsRead)
                    .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking all notifications as read for User {UserId}", userId);
                return false;
            }
        }

        public async Task<int> GetUnreadCountAsync(string userId)
        {
            try
            {
                return await _unitOfWork.GetRepository<Notification>().GetQueryable()
                    .CountAsync(n => n.AppUserId == userId && !n.IsRead && !n.IsDeleted);
            }
            catch
            {
                return 0;
            }
        }

        // ==========================================
        // PRIVATE HELPER METHODS (SignalR & Firebase)
        // ==========================================

        // الميثود دي هتناديها من فوق كدة:
        // await BroadcastNotificationsAsync(notificationsToSave, sender);

        private async Task BroadcastNotificationsAsync(List<Notification> notifications, AppUser? sender)
        {
            if (notifications == null || !notifications.Any()) return;

            // --- 1. SignalR Broadcast (In-App) ---
            try
            {
                string senderName = sender != null ? $"{sender.Name.FirstName} {sender.Name.SecondName}" : "System";
                string? senderImage = sender?.ProfilePicture;

                foreach (var notif in notifications)
                {
                    var dto = new NotificationDto
                    {
                        Id = notif.Id,
                        Title = notif.Title,
                        Body = notif.Body,
                        Type = notif.Type.ToString(),
                        RelatedEntityId = notif.RelatedEntityId,
                        IsRead = notif.IsRead,
                        CreatedAt = notif.CreatedAt,
                        RequiresAction = notif.RequiresAction,
                        ActionStatus = notif.ActionStatus,
                        SenderId = notif.SenderId,
                        SenderName = senderName,
                        SenderImage = senderImage
                    };

                    await _hubContext.Clients.User(notif.AppUserId).SendAsync("ReceiveNotification", dto);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[SignalR] Failed to broadcast real-time notifications.");
            }

            // --- 2. Firebase Cloud Messaging (Push Notifications) ---
            try
            {
                // بنسحب الـ IDs بتاعة المستقبلين من اللستة اللي إنت باعتها
                var receiverIds = notifications.Select(n => n.AppUserId).Distinct().ToList();

                // بناخد أول إشعار عشان نطلع منه الداتا للفايربيز (لأنهم كلهم نفس الـ Title والـ Body)
                var sampleNotif = notifications.First();

                var deviceTokens = await _unitOfWork.GetRepository<UserDeviceToken>().GetQueryable()
                    .Where(t => receiverIds.Contains(t.AppUserId))
                    .Select(t => t.Token)
                    .ToListAsync();

                if (deviceTokens.Any())
                {
                    var message = new MulticastMessage()
                    {
                        Tokens = deviceTokens,
                        Notification = new FirebaseAdmin.Messaging.Notification
                        {
                            Title = sampleNotif.Title,
                            Body = sampleNotif.Body
                        },
                        Data = new Dictionary<string, string>
                {
                    { "Type", sampleNotif.Type.ToString() },
                    { "RelatedEntityId", sampleNotif.RelatedEntityId ?? "" }
                }
                    };

                    var response = await FirebaseMessaging.DefaultInstance.SendEachForMulticastAsync(message);

                    if (response.FailureCount > 0)
                        _logger.LogWarning($"[FCM] {response.FailureCount} push notifications failed to send.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[FCM] Critical error while sending push notifications via Firebase.");
            }
        }

        // --- Save Device Token ---
        public async Task<bool> SaveDeviceTokenAsync(string userId, string token, string deviceType)
        {
            try
            {
                var repo = _unitOfWork.GetRepository<UserDeviceToken>();

                // Check if this physical device token already exists in our database
                var existingToken = await repo.GetQueryable().FirstOrDefaultAsync(t => t.Token == token);

                if (existingToken != null)
                {
                    // If the token exists but belongs to a different user (e.g., another user logged in on the same device),
                    // we update the AppUserId so notifications go to the new user, not the previous one.
                    if (existingToken.AppUserId != userId)
                    {
                        existingToken.AppUserId = userId;
                        repo.Update(existingToken);
                        return await _unitOfWork.CompleteAsync() > 0;
                    }

                    // Token already exists and is correctly mapped to the current user. No action needed.
                    return true;
                }

                // It's a brand new device token, let's persist it.
                await repo.AddAsync(new UserDeviceToken
                {
                    AppUserId = userId,
                    Token = token,
                    DeviceType = deviceType
                });

                return await _unitOfWork.CompleteAsync() > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving device token for User {UserId}", userId);
                return false;
            }
        }

        // --- Remove Device Token (For Logout) ---
        public async Task<bool> RemoveDeviceTokenAsync(string userId, string token)
        {
            try
            {
               
                var deletedRows = await _unitOfWork.GetRepository<UserDeviceToken>().GetQueryable()
                    .Where(t => t.AppUserId == userId && t.Token == token)
                    .ExecuteDeleteAsync();

                // Return true only if at least one row was actually removed from the DB
                return deletedRows > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing device token for User {UserId}", userId);
                return false;
            }
        }
    }
}