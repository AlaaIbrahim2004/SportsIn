using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using SportsInBLL.DTOs;
using SportsInBLL.DTOs.Chat_DTOs;
using SportsInBLL.Hubs;
using SportsInBLL.Interfaces;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace SportsInPL.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;
        private readonly IHubContext<ChatHub> _hubContext; // Injected to bridge HTTP and WebSockets

        public ChatController(IChatService chatService, IHubContext<ChatHub> hubContext)
        {
            _chatService = chatService;
            _hubContext = hubContext;
        }

        // Helper property to extract current authenticated User ID
        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        #region 1. Navigation & Lists

        /// <summary>
        /// Screen 1: Gets all conversations with last messages and unread counts.
        /// </summary>
        [HttpGet("list")]
        public async Task<IActionResult> GetChatList([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _chatService.GetChatListAsync(CurrentUserId, pageNumber, pageSize);
            return Ok(result);
        }

        /// <summary>
        /// Screen 1 - Contacts Tab: Gets all connected friends for starting a new chat.
        /// </summary>
        [HttpGet("contacts")]
        public async Task<IActionResult> GetContacts()
        {
            var result = await _chatService.GetContactsAsync(CurrentUserId);
            return Ok(result);
        }

        /// <summary>
        /// Global Search: Searches through groups and connected users.
        /// </summary>
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string query, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            if (string.IsNullOrWhiteSpace(query)) return BadRequest("Search query cannot be empty.");
            var result = await _chatService.SearchConversationsAsync(CurrentUserId, query, pageNumber, pageSize);
            return Ok(result);
        }

        #endregion

        #region 2. Messaging Operations

        /// <summary>
        /// Screen 2: Sends a message (Text or Media). 
        /// Uses [FromForm] to handle Multipart file uploads (Cloudinary).
        /// </summary>
        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromForm] MessageCreateDto dto)
        {
            // 1. Save message to DB and upload media via Service
            var message = await _chatService.SendMessageAsync(dto, CurrentUserId);

            // 2. Real-time Delivery via SignalR HubContext
            if (dto.GroupId.HasValue)
            {
                // Broadcast to everyone currently joined in the group room
                await _hubContext.Clients.Group(dto.GroupId.Value.ToString())
                    .SendAsync("ReceiveMessage", message);
            }
            else if (!string.IsNullOrEmpty(dto.ReceiverId))
            {
                // Push specifically to the receiver's active connections
                await _hubContext.Clients.Users(CurrentUserId,dto.ReceiverId)
                    .SendAsync("ReceiveMessage", message);
            }

            return Ok(message);
        }

        /// <summary>
        /// Screen 2: Loads history between two users or a group.
        /// </summary>
        [HttpGet("history")]
        public async Task<IActionResult> GetChatHistory([FromQuery] string? targetUserId, [FromQuery] Guid? groupId, [FromQuery] int page = 1)
        {
            var result = await _chatService.GetChatHistoryAsync(CurrentUserId, targetUserId, groupId, page);
            return Ok(result);
        }

        #endregion

        #region 3. Group Operations

        /// <summary>
        /// Logic for creating a new group. Handles group photo upload.
        /// </summary>
        [HttpPost("group/create")]
        public async Task<IActionResult> CreateGroup([FromForm] ChatGroupCreateDto dto)
        {
            // 1. Create group in Database
            try
            {
                var groupId = await _chatService.CreateGroupAsync(dto, CurrentUserId);
                // 2. Notify all added members in real-time so the group appears in their Screen 1 list
                if (dto.MemberIds != null && dto.MemberIds.Any())
                {
                    var groupNotification = new { GroupId = groupId, Title = dto.Title, CreatedBy = CurrentUserId };
                    await _hubContext.Clients.Users(dto.MemberIds).SendAsync("AddedToGroup", groupNotification);
                }
                return Ok(new { GroupId = groupId, Message = "Group created successfully." });
            }
            catch (ArgumentException ex)
            {
               
                return BadRequest(new { Message = ex.Message });
            }
            catch (Exception)
            {
                
                return StatusCode(500, new { Message = "An unexpected error occurred while creating the group." });
            }

         
        }

        #endregion

        #region 4. Edit & Delete

        [HttpPut("message/edit/{id}")]
        public async Task<IActionResult> EditMessage(Guid id, [FromBody] string newContent, [FromQuery] Guid? groupId, [FromQuery] string? receiverId)
        {
            var success = await _chatService.EditMessageAsync(id, newContent, CurrentUserId);
            if (!success) return BadRequest("Could not edit message (Time limit exceeded or unauthorized).");

            // Broadcast the Edit event via SignalR
            if (groupId.HasValue)
            {
                await _hubContext.Clients.Group(groupId.Value.ToString()).SendAsync("MessageEdited", id, newContent);
            }
            else if (!string.IsNullOrEmpty(receiverId))
            {
                await _hubContext.Clients.Users(CurrentUserId, receiverId).SendAsync("MessageEdited", id, newContent);
            }

            // Note: Hub notification for Edit/Delete should be handled similarly to SendMessage
            return Ok(new { message = "Message edited successfully." });
        }

        [HttpDelete("message/delete/{id}")]
        public async Task<IActionResult> DeleteMessage(Guid id, [FromQuery] Guid? groupId, [FromQuery] string? receiverId)
        {
            var success = await _chatService.DeleteMessageAsync(id, CurrentUserId);
            if (!success) return NotFound();

            // Broadcast the Delete event via SignalR
            if (groupId.HasValue)
            {
                await _hubContext.Clients.Group(groupId.Value.ToString()).SendAsync("MessageDeleted", id);
            }
            else if (!string.IsNullOrEmpty(receiverId))
            {
                await _hubContext.Clients.Users(CurrentUserId, receiverId).SendAsync("MessageDeleted", id);
            }


            return Ok(new { message = "Message deleted successfully." });
        }

        #endregion
    }
}