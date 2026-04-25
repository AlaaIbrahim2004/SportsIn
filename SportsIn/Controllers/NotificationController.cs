using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsInBLL.DTOs.Notifications;
using SportsInBLL.Interfaces;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SportsInPL.Controllers
{
    /// <summary>
    /// Controller for managing user notifications (Retrieval and Status Updates).
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Must be logged in to see notifications
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        /// <summary>
        /// Gets the paginated list of notifications for the logged-in user.
        /// </summary>
        /// <param name="category">Filter by UI Tabs. Accepted values: "recent", "requests", "reactions", "opportunities".</param>
        /// <param name="pageNumber">Page number for pagination.</param>
        /// <param name="pageSize">Number of items per page.</param>
        [HttpGet]
        public async Task<IActionResult> GetMyNotifications(
            [FromQuery] string? category = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _notificationService.GetUserNotificationsAsync(userId, category, pageNumber, pageSize);
            return Ok(result);
        }

        /// <summary>
        /// Marks a specific notification as read.
        /// </summary>
        [HttpPut("{id}/read")]
        public async Task<IActionResult> MarkAsRead(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var success = await _notificationService.MarkAsReadAsync(id, userId);

            if (success) return Ok(new { message = "Notification marked as read." });
            return NotFound(new { message = "Notification not found." });
        }

        /// <summary>
        /// Marks all unread notifications as read for the logged-in user.
        /// Mirrors the "Make all as read" button in the Figma design.
        /// </summary>
        [HttpPut("read-all")]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            await _notificationService.MarkAllAsReadAsync(userId);
            return Ok(new { message = "All notifications marked as read." });
        }

        [HttpGet("unread-count")]
        public async Task<IActionResult> GetUnreadCount()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var count = await _notificationService.GetUnreadCountAsync(userId);
            return Ok(new { unreadCount = count });
        }

        [HttpPost("save-device-token")]
        public async Task<IActionResult> SaveDeviceToken([FromBody] DeviceTokenDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _notificationService.SaveDeviceTokenAsync(userId, dto.Token, dto.DeviceType);

            if (result)
                return Ok(new { message = "Device token saved successfully." });

            return BadRequest("Failed to save device token.");
        }
        [HttpDelete("remove-device-token/{token}")]
        public async Task<IActionResult> RemoveDeviceToken(string token)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _notificationService.RemoveDeviceTokenAsync(userId, token);
            if (result)
                return Ok(new { message = "Device token removed successfully." });

            return NotFound(new { message = "Token not found or already removed." });

        }


        [HttpPost("test-firebase-connection")]
        [AllowAnonymous] // عشان تجرب من غير Login
        public async Task<IActionResult> TestFirebaseConnection([FromBody] string realToken)
        {
            try
            {
                var message = new FirebaseAdmin.Messaging.Message()
                {
                    Token = realToken, // التوكن الحقيقي اللي زميلك بعته
                    Notification = new FirebaseAdmin.Messaging.Notification
                    {
                        Title = "SportsIn 🚀",
                        Body = "Hi Heba!"
                    }
                };

                // بنبعت الرسالة
                string response = await FirebaseAdmin.Messaging.FirebaseMessaging.DefaultInstance.SendAsync(message);

                return Ok(new
                {
                    status = "Success ✅",
                    message = "Delivered successfully",
                    fcmMessageId = response
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    status = "Failed ❌",
                    error = ex.Message
                });
            }
        }
    }
}