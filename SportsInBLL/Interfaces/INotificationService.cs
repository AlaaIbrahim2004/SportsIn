using SportsInBLL.DTOs.Notifications;
using SportsInBLL.DTOs.Shared;
using SportsInDAL.Data.Entities.Enums.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.Interfaces
{
    public interface INotificationService
    {
        Task<bool> SendNotificationAsync(List<string> receiverIds, string? senderId, string title, string body, NotificationType type, string? relatedEntityId);
        Task<PagedResultDto<NotificationDto>> GetUserNotificationsAsync(string userId, string? category = null, int pageNumber = 1, int pageSize = 20);
        Task<bool> MarkAsReadAsync(Guid notificationId, string userId);
        Task<bool> MarkAllAsReadAsync(string userId);
        Task<int> GetUnreadCountAsync(string userId);
        Task<bool> DeleteRelatedNotificationsAsync(string relatedEntityId, NotificationType type, string? senderId = null);
        Task<bool> SaveDeviceTokenAsync(string userId, string token, string deviceType);
        Task<bool> RemoveDeviceTokenAsync(string userId, string token);
    }
}
