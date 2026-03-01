using SportsInBLL.DTOs;
using SportsInBLL.DTOs.Chat_DTOs;
using SportsInBLL.DTOs.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SportsInBLL.Interfaces
{
    /// <summary>
    /// Business logic interface for the Messaging module.
    /// Handles data persistence and business rules before SignalR broadcasts.
    /// </summary>
    public interface IChatService
    {
        // --- Screen 1: Overview & Search ---
        Task<PagedResultDto<ChatListItemDto>> GetChatListAsync(string userId, int pageNumber = 1, int pageSize = 10);
        Task<IEnumerable<ChatSearchDto>> GetContactsAsync(string userId);
        Task<PagedResultDto<ChatSearchDto>> SearchConversationsAsync(string userId, string query, int pageNumber = 1, int pageSize = 10);

        // --- Screen 2: Messaging Logic ---
        Task<MessageReadDto> SendMessageAsync(MessageCreateDto dto, string senderId);
        Task<PagedResultDto<MessageReadDto>> GetChatHistoryAsync(string currentUserId, string? targetUserId, Guid? groupId, int page = 1);
        Task<bool> EditMessageAsync(Guid messageId, string newContent, string senderId);
        Task<bool> DeleteMessageAsync(Guid messageId, string userId);

        // --- Ticks & Presence System ---
        Task MarkAsSeenAsync(string currentUserId, string? senderId, Guid? groupId);
        Task UpdateMessageStatusAsync(Guid messageId, int status);
        Task UpdateUserPresenceAsync(string userId, bool isOnline);

        // --- Screen 3: Group Management ---
        Task<Guid> CreateGroupAsync(ChatGroupCreateDto dto, string adminId);
        Task<IEnumerable<Guid>> GetUserGroupIdsAsync(string userId);
    }
}