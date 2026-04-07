using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SportsInBLL.DTOs;
using SportsInBLL.DTOs.Chat_DTOs;
using SportsInBLL.DTOs.OpportunityDtos;
using SportsInBLL.DTOs.Shared;
using SportsInBLL.Interfaces;
using SportsInDAL.Data.Entities;
using SportsInDAL.Data.Entities.Chat;
using SportsInDAL.Data.Entities.Enums;
using SportsInDAL.Data.Entities.Profile;
using SportsInDAL.Repositories;
using SportsInDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace SportsInBLL.Services
{
    public class ChatService : IChatService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICloudinaryService _cloudinaryService;
        private readonly ILogger<ChatService> _logger;

        public ChatService(IUnitOfWork unitOfWork, ICloudinaryService cloudinaryService, ILogger<ChatService> logger)
        {
            _unitOfWork = unitOfWork;
            _cloudinaryService = cloudinaryService;
            _logger = logger;
        }

        #region 1. Message List & Search

        public async Task<PagedResultDto<ChatListItemDto>> GetChatListAsync(string userId, int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var messageRepo = _unitOfWork.GetRepository<Message>();
                var groupMemberRepo = _unitOfWork.GetRepository<ChatGroupMember>();
                var userRepo = _unitOfWork.GetRepository<AppUser>();
                var groupRepo = _unitOfWork.GetRepository<ChatGroup>();

                var privateLastMessages = await messageRepo.GetQueryable()
                    .AsNoTracking()
                    .Where(m => !m.IsDeleted && m.GroupId == null && (m.SenderId == userId || m.ReceiverId == userId))
                    .GroupBy(m => m.SenderId == userId ? m.ReceiverId : m.SenderId)
                    .Select(g => g.OrderByDescending(m => m.SentAt).First())
                    .ToListAsync();

                var groupLastMessages = await groupMemberRepo.GetQueryable()
                    .AsNoTracking()
                    .Where(gm => gm.UserId == userId)
                    .Select(gm => gm.Group.Messages
                        .Where(m => !m.IsDeleted)
                        .OrderByDescending(m => m.SentAt)
                        .FirstOrDefault())
                    .Where(m => m != null)
                    .ToListAsync();
                var totalCount = privateLastMessages.Count + groupLastMessages.Count;

                var combined = privateLastMessages.Concat(groupLastMessages!)
                    .OrderByDescending(m => m!.SentAt)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var result = new List<ChatListItemDto>();
                foreach (var m in combined)
                {
                    bool isGroup = m!.GroupId != null;

                    string targetId = "";
                    string name = "";
                    string? imageUrl = null;
                    bool isOnline = false;

                    if (isGroup)
                    {
                        var group = await groupRepo.GetQueryable().FirstOrDefaultAsync(g => g.Id == m.GroupId);
                        targetId = group!.Id.ToString();
                        name = group.Title;
                        imageUrl = group.GroupPhotoUrl;
                    }
                    else
                    {
                        var otherUserId = m.SenderId == userId ? m.ReceiverId : m.SenderId;
                        var otherUser = await userRepo.GetQueryable().FirstOrDefaultAsync(u => u.Id == otherUserId);

                        targetId = otherUser!.Id;
                        name = otherUser.Name != null ? $"{otherUser.Name.FirstName} {otherUser.Name.SecondName}" : "Unknown User";
                        imageUrl = otherUser.ProfilePicture;
                        isOnline = otherUser.IsOnline;
                    }

                    result.Add(new ChatListItemDto
                    {
                        TargetId = targetId,
                        Name = name,
                        ImageUrl = imageUrl,
                        LastMessage = m.Content,
                        LastMessageTime = m.SentAt,
                        IsGroup = isGroup,
                        IsOnline = isOnline,
                        LastMessageStatus = (int)m.Status,
                        UnreadCount = await messageRepo.GetQueryable().CountAsync(msg =>
                            !msg.IsDeleted &&
                            msg.Status != MessageStatus.Seen &&
                            (isGroup
                                ? (msg.GroupId == m.GroupId && msg.SenderId != userId)
                                : (msg.SenderId == targetId && msg.ReceiverId == userId)
                            )
                        )
                    });
                }
                return new PagedResultDto<ChatListItemDto>
                {
                    Items = result,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching Chat List for User: {UserId}", userId);
                throw new ApplicationException("Failed to retrieve chat list.", ex);
            }
        }

        public async Task<IEnumerable<ChatSearchDto>> GetContactsAsync(string userId)
        {
            try
            {
                var connectionRepo = _unitOfWork.GetRepository<UserConnection>();
                var userRepo = _unitOfWork.GetRepository<AppUser>();

                var contactIds = await connectionRepo.GetQueryable()
                    .AsNoTracking()
                    .Where(c => c.Status == "Accepted" && (c.SenderId == userId || c.ReceiverId == userId))
                    .Select(c => c.SenderId == userId ? c.ReceiverId : c.SenderId)
                    .ToListAsync();

                return await userRepo.GetQueryable()
                    .AsNoTracking()
                    .Where(u => contactIds.Contains(u.Id))
                    .OrderByDescending(u => u.IsOnline)
                    .ThenBy(u => u.Name.FirstName)
                    .Select(u => new ChatSearchDto
                    {
                        Id = u.Id,
                        Title = u.Name != null ? u.Name.FirstName + " " + u.Name.SecondName : "Unknown",
                        ImageUrl = u.ProfilePicture,
                        Type = "User",
                        IsOnline = u.IsOnline
                    }).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching Contacts for User: {UserId}", userId);
                throw new ApplicationException("Failed to retrieve contacts.", ex);
            }
        }

        public async Task<PagedResultDto<ChatSearchDto>> SearchConversationsAsync(string userId, string query, int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                query = query.ToLower();

                var groups = await _unitOfWork.GetRepository<ChatGroupMember>().GetQueryable()
                    .AsNoTracking()
                    .Where(gm => gm.UserId == userId && gm.Group.Title.ToLower().Contains(query))
                    .Select(gm => new ChatSearchDto { Id = gm.GroupId.ToString(), Title = gm.Group.Title, ImageUrl = gm.Group.GroupPhotoUrl, Type = "Group" })
                    .ToListAsync();


                var chattedUserIds = await _unitOfWork.GetRepository<Message>().GetQueryable()
                    .AsNoTracking()
                    .Where(m => m.GroupId == null && (m.SenderId == userId || m.ReceiverId == userId))
                    .Select(m => m.SenderId == userId ? m.ReceiverId : m.SenderId)
                    .Distinct()
                    .ToListAsync();

                var contactIds = await _unitOfWork.GetRepository<UserConnection>().GetQueryable()
                   .AsNoTracking()
                   .Where(c => c.Status == "Accepted" && (c.SenderId == userId || c.ReceiverId == userId))
                   .Select(c => c.SenderId == userId ? c.ReceiverId : c.SenderId)
                   .ToListAsync();

                var allRelevantUserIds = chattedUserIds.Concat(contactIds)
                  .Where(id => !string.IsNullOrEmpty(id))
                  .Distinct()
                  .ToList();

                var connections = await _unitOfWork.GetRepository<AppUser>().GetQueryable()
                   .AsNoTracking()
                   .Where(u => allRelevantUserIds.Contains(u.Id) &&
                               u.Name != null &&
                               (u.Name.FirstName.ToLower().Contains(query) || u.Name.SecondName.ToLower().Contains(query)))
                   .Select(u => new ChatSearchDto
                   {
                       Id = u.Id,
                       Title = u.Name != null ? $"{u.Name.FirstName} {u.Name.SecondName}" : "Unknown User",
                       ImageUrl = u.ProfilePicture,
                       Type = "User",
                       IsOnline = u.IsOnline
                   })
                   .ToListAsync();

                var combined = groups.Concat(connections).ToList();

                var totalCount = combined.Count;

                var items = combined
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                return new PagedResultDto<ChatSearchDto>
                {
                    Items = items,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while searching conversations for query: {Query}", query);
                throw new ApplicationException("Failed to search conversations.", ex);
            }
        }

        #endregion

        #region 2. Core Messaging Logic

        public async Task<MessageReadDto> SendMessageAsync(MessageCreateDto dto, string senderId)
        {
            try
            {
                if (!dto.IsValid()) throw new ArgumentException("Message content or attachment missing.");
                string? attachmentUrl = null;
                if (dto.Attachment != null)
                {
                    if (dto.Attachment.ContentType.Contains("image"))
                        attachmentUrl = await _cloudinaryService.UploadImageAsync(dto.Attachment);
                    else if (dto.Attachment.ContentType.Contains("video"))
                        attachmentUrl = await _cloudinaryService.UploadVideoAsync(dto.Attachment);
                }
                var message = new Message
                {
                    Content = dto.Content ?? "",
                    AttachmentUrl = attachmentUrl,
                    SenderId = senderId,
                    ReceiverId = dto.ReceiverId,
                    GroupId = dto.GroupId,
                    Status = MessageStatus.Sent
                };

                await _unitOfWork.GetRepository<Message>().AddAsync(message);
                await _unitOfWork.CompleteAsync();

                return new MessageReadDto
                {
                    Id = message.Id,
                    Content = message.Content,
                    AttachmentUrl = message.AttachmentUrl,
                    SentAt = message.SentAt,
                    SenderId = senderId,
                    IsMe = true,
                    Status = (int)message.Status
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while sending message from User: {SenderId}", senderId);
                throw new ApplicationException("Failed to send message.", ex);
            }
        }

        public async Task<PagedResultDto<MessageReadDto>> GetChatHistoryAsync(string currentUserId, string? targetUserId, Guid? groupId, int page = 1)
        {
            try
            {
                var query = _unitOfWork.GetRepository<Message>().GetQueryable().AsNoTracking().Where(m => !m.IsDeleted);

                if (groupId.HasValue)
                    query = query.Where(m => m.GroupId == groupId);
                else
                    query = query.Where(m => (m.SenderId == currentUserId && m.ReceiverId == targetUserId) ||
                                             (m.SenderId == targetUserId && m.ReceiverId == currentUserId));

                var totalCount = await query.CountAsync();

                var result = await query.OrderByDescending(m => m.SentAt).Skip((page - 1) * 20).Take(20)
                    .Select(m => new MessageReadDto
                    {
                        Id = m.Id,
                        Content = m.Content,
                        AttachmentUrl = m.AttachmentUrl,
                        SentAt = m.SentAt,
                        SenderId = m.SenderId,
                        IsMe = m.SenderId == currentUserId,
                        IsEdited = m.IsEdited,
                        Status = (int)m.Status
                    }).Reverse().ToListAsync();
                return new PagedResultDto<MessageReadDto>
                {
                    Items = result,
                    TotalCount = totalCount,
                    PageNumber = page,
                    PageSize = 20
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching chat history.");
                throw new ApplicationException("Failed to load chat history.", ex);
            }
        }

        public async Task<bool> EditMessageAsync(Guid messageId, string newContent, string senderId)
        {
            try
            {
                var message = await _unitOfWork.GetRepository<Message>().GetQueryable()
                    .FirstOrDefaultAsync(m => m.Id == messageId && m.SenderId == senderId && !m.IsDeleted);

                if (message == null || (DateTime.UtcNow - message.SentAt).TotalMinutes > 15) return false;

                message.Content = newContent;
                message.IsEdited = true;
                message.UpdatedAt = DateTime.UtcNow;

                _unitOfWork.GetRepository<Message>().Update(message);

                return await _unitOfWork.CompleteAsync() > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error editing message: {MessageId}", messageId);
                return false;
            }
        }

        public async Task<bool> DeleteMessageAsync(Guid messageId, string userId)
        {
            try
            {
                var message = await _unitOfWork.GetRepository<Message>().GetQueryable()
                    .FirstOrDefaultAsync(m => m.Id == messageId && m.SenderId == userId && !m.IsDeleted);

                if (message == null) return false;

                message.IsDeleted = true;
                message.DeletedAt = DateTime.UtcNow;
                _unitOfWork.GetRepository<Message>().Update(message);

                return await _unitOfWork.CompleteAsync() > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting message: {MessageId}", messageId);
                return false;
            }
        }

        #endregion

        #region 3. Presence & Status Updates

        public async Task MarkAsSeenAsync(string currentUserId, string? senderId, Guid? groupId)
        {
            try
            {
                var query = _unitOfWork.GetRepository<Message>().GetQueryable()
                    .Where(m => m.Status != MessageStatus.Seen);

                if (groupId.HasValue)
                    query = query.Where(m => m.GroupId == groupId && m.SenderId != currentUserId);
                else
                    query = query.Where(m => m.SenderId == senderId && m.ReceiverId == currentUserId);

                await query.ExecuteUpdateAsync(s => s
                    .SetProperty(m => m.Status, MessageStatus.Seen)
                    .SetProperty(m => m.SeenAt, DateTime.UtcNow));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking messages as seen for User: {UserId}", currentUserId);
            }
        }

        public async Task UpdateMessageStatusAsync(Guid messageId, int status)
        {
            try
            {
                var message = await _unitOfWork.GetRepository<Message>().GetByIdAsync(messageId);
                if (message != null)
                {
                    message.Status = (MessageStatus)status;
                    if (status == 2) message.DeliveredAt = DateTime.UtcNow;
                    if (status == 3) message.SeenAt = DateTime.UtcNow;
                    await _unitOfWork.CompleteAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating status for Message: {MessageId}", messageId);
            }
        }

        public async Task UpdateUserPresenceAsync(string userId, bool isOnline)
        {
            try
            {
                var user = await _unitOfWork.GetRepository<AppUser>().GetByIdAsync(userId);
                if (user != null)
                {
                    user.IsOnline = isOnline;
                    user.LastSeen = DateTime.UtcNow;
                    await _unitOfWork.CompleteAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating presence for User: {UserId}", userId);
            }
        }

        public async Task<IEnumerable<Guid>> GetUserGroupIdsAsync(string userId)
        {
            try
            {
                return await _unitOfWork.GetRepository<ChatGroupMember>().GetQueryable()
                    .AsNoTracking()
                    .Where(gm => gm.UserId == userId)
                    .Select(gm => gm.GroupId)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching group IDs for User: {UserId}", userId);
                return new List<Guid>();
            }
        }

        #endregion

        public async Task<Guid> CreateGroupAsync(ChatGroupCreateDto dto, string adminId)
        {
            try
            {
                if (dto.MemberIds != null && dto.MemberIds.Any())
                {
                    var validUsersCount = await _unitOfWork.GetRepository<AppUser>().GetQueryable()
                        .CountAsync(u => dto.MemberIds.Contains(u.Id));

                    if (validUsersCount != dto.MemberIds.Count)
                    {
                        throw new ArgumentException("One or more selected users do not exist.");
                    }
                }
                string? photo = null;
                if (dto.GroupPhoto != null)
                    photo = await _cloudinaryService.UploadImageAsync(dto.GroupPhoto);

                var group = new ChatGroup
                {
                    Title = dto.Title,
                    Description = dto.Description,
                    GroupPhotoUrl = photo,
                    AdminId = adminId
                };

                var groupRepo = _unitOfWork.GetRepository<ChatGroup>();
                await groupRepo.AddAsync(group);

                group.Members.Add(new ChatGroupMember { UserId = adminId, IsAdmin = true });
                foreach (var id in dto.MemberIds)
                    group.Members.Add(new ChatGroupMember { UserId = id });

                await _unitOfWork.CompleteAsync();
                return group.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating group by Admin: {AdminId}", adminId);
                throw new ApplicationException("Failed to create chat group.", ex);
            }
        }
    }
}