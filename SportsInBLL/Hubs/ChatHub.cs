using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using SportsInBLL.DTOs;
using SportsInBLL.DTOs.Chat_DTOs;
using SportsInBLL.Interfaces;
using SportsInDAL.Data.Entities.Enums;
using System;
using System.Threading.Tasks;

namespace SportsInBLL.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly IChatService _chatService;

        public ChatHub(IChatService chatService)
        {
            _chatService = chatService;
        }

        #region Connection Logic

        public override async Task OnConnectedAsync()
        {
            var userId = Context.UserIdentifier;
            if (userId != null)
            {
                await _chatService.UpdateUserPresenceAsync(userId, true);
                await Clients.Others.SendAsync("UserStatusChanged", userId, true,DateTime.UtcNow);
                // --- [THE SOLUTION] Auto-Join all user groups in memory ---
                // We fetch group IDs from DB and add this connection to their SignalR rooms
                var userGroupIds = await _chatService.GetUserGroupIdsAsync(userId);
                foreach (var groupId in userGroupIds)
                {
                    await Groups.AddToGroupAsync(Context.ConnectionId, groupId.ToString());
                }
            }
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.UserIdentifier;
            if (userId != null)
            {
                await _chatService.UpdateUserPresenceAsync(userId, false);
                await Clients.Others.SendAsync("UserStatusChanged", userId, false,DateTime.UtcNow);
            }
            await base.OnDisconnectedAsync(exception);
        }

        #endregion

        #region Core Messaging

        //public async Task SendMessage(MessageCreateDto dto)
        //{
        //    var senderId = Context.UserIdentifier;
        //    if (senderId == null) return;

        //    var messageReadDto = await _chatService.SendMessageAsync(dto, senderId);

        //    if (dto.GroupId.HasValue)
        //    {
        //        await Clients.Group(dto.GroupId.Value.ToString()).SendAsync("ReceiveMessage", messageReadDto);
        //    }
        //    else if (!string.IsNullOrEmpty(dto.ReceiverId))
        //    {
        //        await Clients.User(dto.ReceiverId).SendAsync("ReceiveMessage", messageReadDto);
        //    }
        //}

        //public async Task EditMessage(Guid messageId, string newContent, string? receiverId, Guid? groupId)
        //{
        //    var senderId = Context.UserIdentifier;
        //    if (senderId == null) return;

        //    var success = await _chatService.EditMessageAsync(messageId, newContent, senderId);
        //    if (success)
        //    {
        //        if (groupId.HasValue)
        //            await Clients.Group(groupId.Value.ToString()).SendAsync("MessageEdited", messageId, newContent);
        //        else if (!string.IsNullOrEmpty(receiverId))
        //            await Clients.User(receiverId).SendAsync("MessageEdited", messageId, newContent);
        //    }
        //}

        //public async Task DeleteMessage(Guid messageId, string? receiverId, Guid? groupId)
        //{
        //    var userId = Context.UserIdentifier;
        //    if (userId == null) return;

        //    var success = await _chatService.DeleteMessageAsync(messageId, userId);
        //    if (success)
        //    {
        //        if (groupId.HasValue)
        //            await Clients.Group(groupId.Value.ToString()).SendAsync("MessageDeleted", messageId);
        //        else if (!string.IsNullOrEmpty(receiverId))
        //            await Clients.User(receiverId).SendAsync("MessageDeleted", messageId);
        //    }
        //}


        #endregion

        #region Ticks & Interaction

        public async Task NotifyDelivered(Guid messageId, string senderId)
        {
            await _chatService.UpdateMessageStatusAsync(messageId, (int)MessageStatus.Delivered);
            await Clients.User(senderId).SendAsync("MessageStatusChanged", messageId, (int)MessageStatus.Delivered);
        }

        public async Task NotifySeen(string? senderId, Guid? groupId)
        {
            var currentUserId = Context.UserIdentifier;
            if (currentUserId == null) return;

            await _chatService.MarkAsSeenAsync(currentUserId, senderId, groupId);

            if (groupId.HasValue)
                await Clients.Group(groupId.Value.ToString()).SendAsync("ConversationSeen", currentUserId, groupId);
            else if (!string.IsNullOrEmpty(senderId))
                await Clients.User(senderId).SendAsync("ConversationSeen", currentUserId, null);
        }

        public async Task SendTypingNotification(string targetId, bool isTyping)
        {
            var userId = Context.UserIdentifier;
            await Clients.User(targetId).SendAsync("UserTyping", userId, isTyping);
        }

        #endregion

        #region Group Subscription

        public async Task JoinGroup(string groupId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupId);
        }

        public async Task LeaveGroup(string groupId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupId);
        }

        #endregion
    }
}