using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SportsInBLL.DTOs;
using SportsInBLL.DTOs.Notifications;
using SportsInBLL.DTOs.Shared;
using SportsInBLL.Hubs;
using SportsInBLL.Interfaces;
using SportsInDAL.Data.Entities;
using SportsInDAL.Data.Entities.Enums;
using SportsInDAL.Data.Entities.Enums.Notifications;
using SportsInDAL.Data.Entities.Notifications;
using SportsInDAL.Repositories;
using SportsInDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SportsInBLL.Services
{
    /// <summary>
    /// Centralized Notification Service.
    /// Handles saving to the database and broadcasting via SignalR in one atomic operation.
    /// </summary>
    public class NotificationService : INotificationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly ILogger<NotificationService> _logger; //Added Logger for error tracking

        public NotificationService(
            IUnitOfWork unitOfWork,
            IHubContext<NotificationHub> hubContext,
            ILogger<NotificationService> logger)
        {
            _unitOfWork = unitOfWork;
            _hubContext = hubContext;
            _logger = logger;
        }

        // --- 1. Send Notification ---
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

                //Business Rule: Prevent duplicates to avoid sending multiple notifications to the same person
                var uniqueReceiverIds = receiverIds.Distinct().ToList();
                var notifications = new List<Notification>();

                // 1. Prepare Entities for DB insertion
                foreach (var receiverId in uniqueReceiverIds)
                {
                    // Prevent sending a notification to the user who triggered the action
                    if (receiverId == senderId) continue;

                    notifications.Add(new Notification
                    {
                        AppUserId = receiverId,
                        SenderId = senderId,
                        Title = title,
                        Body = body,
                        Type = type,
                        RelatedEntityId = relatedEntityId,
                        CreatedAt = DateTime.UtcNow,
                        IsRead = false
                    });
                }

                // If the sender was only sending to themselves, the list will be empty. No need to hit the DB.
                if (!notifications.Any()) return true;

                // 2. Save to Database (Persistence)
                var repo = _unitOfWork.GetRepository<Notification>();
                foreach (var notif in notifications)
                {
                    await repo.AddAsync(notif);
                }

                var saved = await _unitOfWork.CompleteAsync() > 0;

                // 3. Broadcast Real-time via SignalR (If saved successfully)
                if (saved)
                {
                    // Fetch Sender Details to populate the DTO for the Mobile UI Avatar
                    string? senderName = "System";
                    string? senderImage = null;

                    if (!string.IsNullOrEmpty(senderId))
                    {
                        var sender = await _unitOfWork.GetRepository<AppUser>().GetByIdAsync(senderId);
                        if (sender != null)
                        {
                            senderName = sender.Name?.FirstName + " " + sender.Name?.SecondName;
                            senderImage = sender.ProfilePicture;
                        }
                    }

                    // Broadcast to each receiver individually
                    foreach (var notif in notifications)
                    {
                        var dto = new NotificationDto
                        {
                            Id = notif.Id,
                            Title = notif.Title,
                            Body = notif.Body,
                            Type = notif.Type.ToString(), // Convert Enum to String for mobile ease of use
                            RelatedEntityId = notif.RelatedEntityId,
                            IsRead = notif.IsRead,
                            CreatedAt = notif.CreatedAt,
                            SenderId = notif.SenderId,
                            SenderName = senderName,
                            SenderImage = senderImage
                        };

                        // Broadcast event to the specific user's active connections
                        await _hubContext.Clients.User(notif.AppUserId).SendAsync("ReceiveNotification", dto);
                    }
                }

                return saved;
            }
            catch (Exception ex)
            {
                //Catch and log the error for tracking purposes
                _logger.LogError(ex, "Error occurred while sending notification. Type: {Type}", type);
                return false;
            }
        }

        // --- 2. Retrieve Notifications (For Mobile App) ---
        public async Task<PagedResultDto<NotificationDto>> GetUserNotificationsAsync(string userId, string? category = null, int pageNumber = 1, int pageSize = 20)
        {
            try
            {
                var query = _unitOfWork.GetRepository<Notification>().GetQueryable()
                    .Where(n => n.AppUserId == userId);

                // Apply filtering based on Mobile UI Tabs (Recent, Requests, Reactions, Opportunities)
                if (!string.IsNullOrWhiteSpace(category))
                {
                    var lowerCategory = category.ToLower();

                    // Exact Match (==) is used because n.Type is an Enum (Integer), not a String.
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
                    else if (lowerCategory == "recent")
                    {
                        // Filter for notifications created within the last 24 hours (Today)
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
                        // Left Join happens automatically via EF Core projection
                        SenderName = n.Sender != null ? $"{n.Sender.Name.FirstName} {n.Sender.Name.SecondName}" : "System",
                        SenderImage = n.Sender != null ? n.Sender.ProfilePicture : null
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
                _logger.LogError(ex, "Error occurred while retrieving notifications for User: {UserId}", userId);
                // Return an empty list instead of throwing a 500 error to the mobile app
                return new PagedResultDto<NotificationDto>
                {
                    Items = new List<NotificationDto>(),
                    TotalCount = 0,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
        }

        // --- 3. Update Notification Status ---
        public async Task<bool> MarkAsReadAsync(Guid notificationId, string userId)
        {
            try
            {
                var notification = await _unitOfWork.GetRepository<Notification>().GetQueryable()
                    .FirstOrDefaultAsync(n => n.Id == notificationId && n.AppUserId == userId && !n.IsRead);

                if (notification == null) return false;

                notification.IsRead = true;
                _unitOfWork.GetRepository<Notification>().Update(notification);
                return await _unitOfWork.CompleteAsync() > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking notification {NotificationId} as read for User {UserId}", notificationId, userId);
                return false;
            }
        }

        public async Task<bool> MarkAllAsReadAsync(string userId)
        {
            try
            {
                // Bulk update using ExecuteUpdateAsync for massive performance gain
                var updatedRows = await _unitOfWork.GetRepository<Notification>().GetQueryable()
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
                    .CountAsync(n => n.AppUserId == userId && !n.IsRead);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting unread notification count for User {UserId}", userId);
                return 0;
            }
        } 
    }
}