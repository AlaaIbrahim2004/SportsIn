using Microsoft.EntityFrameworkCore;
using SportsInBLL.DTOs;
using SportsInBLL.DTOs.Chat_DTOs; 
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

namespace SportsInBLL.Services
{
    public class ChatService : IChatService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICloudinaryService _cloudinaryService;

        public ChatService(IUnitOfWork unitOfWork, ICloudinaryService cloudinaryService)
        {
            _unitOfWork = unitOfWork;
            _cloudinaryService = cloudinaryService;
        }

        #region 1. Message List & Search

        public async Task<IEnumerable<ChatListItemDto>> GetChatListAsync(string userId, int pageNumber = 1, int pageSize = 10)
        {
            var messageRepo = _unitOfWork.GetRepository<Message>();
            var groupMemberRepo = _unitOfWork.GetRepository<ChatGroupMember>();

            // Fetch latest private messages
            var privateLastMessages = await messageRepo.GetQueryable()
                .AsNoTracking()
                .Where(m => !m.IsDeleted && m.GroupId == null && (m.SenderId == userId || m.ReceiverId == userId))
                .GroupBy(m => m.SenderId == userId ? m.ReceiverId : m.SenderId)
                .Select(g => g.OrderByDescending(m => m.SentAt).First())
                .ToListAsync();

            // Fetch latest messages from groups the user belongs to
            var groupLastMessages = await groupMemberRepo.GetQueryable()
                .AsNoTracking()
                .Where(gm => gm.UserId == userId)
                .Select(gm => gm.Group.Messages
                    .Where(m => !m.IsDeleted)
                    .OrderByDescending(m => m.SentAt)
                    .FirstOrDefault())
                .Where(m => m != null)
                .ToListAsync();

            var combined = privateLastMessages.Concat(groupLastMessages!)
                .OrderByDescending(m => m!.SentAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize);

            var result = new List<ChatListItemDto>();
            foreach (var m in combined)
            {
                bool isGroup = m.GroupId != null;
                var targetUser = isGroup ? null : (m.SenderId == userId ? m.Receiver : m.Sender);

                result.Add(new ChatListItemDto
                {
                    TargetId = isGroup ? m.GroupId.ToString()! : targetUser!.Id,
                    Name = isGroup ? m.Group!.Title : $"{targetUser!.Name.FirstName} {targetUser.Name.SecondName}",
                    ImageUrl = isGroup ? m.Group!.GroupPhotoUrl : targetUser!.ProfilePicture,
                    LastMessage = m.Content,
                    LastMessageTime = m.SentAt,
                    IsGroup = isGroup,
                    IsOnline = !isGroup && targetUser!.IsOnline,
                    LastMessageStatus = (int)m.Status,
                    UnreadCount = await messageRepo.GetQueryable().CountAsync(msg =>
                        !msg.IsDeleted && msg.Status != MessageStatus.Seen &&
                        (isGroup ? msg.GroupId == m.GroupId : msg.SenderId == targetUser!.Id) &&
                        msg.ReceiverId == userId)
                });
            }
            return result;
        }

        public async Task<IEnumerable<ChatSearchDto>> GetContactsAsync(string userId)
        {
            return await _unitOfWork.GetRepository<UserConnection>().GetQueryable()
                .AsNoTracking()
                .Where(c => c.Status == "Accepted" && (c.SenderId == userId || c.ReceiverId == userId))
                .Select(c => c.SenderId == userId ? c.Receiver : c.Sender)
                .OrderByDescending(u => u.IsOnline) 
                .ThenBy(u => u.Name.FirstName)
                .Select(u => new ChatSearchDto
                {
                    Id = u.Id,
                    Title = $"{u.Name.FirstName} {u.Name.SecondName}",
                    ImageUrl = u.ProfilePicture,
                    Type = "User",
                    IsOnline = u.IsOnline
                })
                .ToListAsync();
        }


        public async Task<IEnumerable<ChatSearchDto>> SearchConversationsAsync(string userId, string query, int pageNumber = 1, int pageSize = 10)
        {
            query = query.ToLower();

            var groups = await _unitOfWork.GetRepository<ChatGroupMember>().GetQueryable()
                .AsNoTracking()
                .Where(gm => gm.UserId == userId && gm.Group.Title.ToLower().Contains(query))
                .Select(gm => new ChatSearchDto { Id = gm.GroupId.ToString(), Title = gm.Group.Title, ImageUrl = gm.Group.GroupPhotoUrl, Type = "Group" })
                .ToListAsync();

            var connections = await _unitOfWork.GetRepository<UserConnection>().GetQueryable()
               .AsNoTracking()
               .Where(c => c.Status == "Accepted" && (c.SenderId == userId || c.ReceiverId == userId))
               .Select(c => c.SenderId == userId ? c.Receiver : c.Sender)
               .Where(u => u.Name.FirstName.ToLower().Contains(query) || u.Name.SecondName.ToLower().Contains(query))
               .Select(u => new ChatSearchDto
               {
                   Id = u.Id,
                   Title = $"{u.Name.FirstName} {u.Name.SecondName}",
                   ImageUrl = u.ProfilePicture,
                   Type = "User",
                   IsOnline = u.IsOnline
               })
               .ToListAsync();

            return groups.Concat(connections).Skip((pageNumber - 1) * pageSize).Take(pageSize);
        }

        #endregion

        #region 2. Core Messaging Logic

        public async Task<MessageReadDto> SendMessageAsync(MessageCreateDto dto, string senderId)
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

        public async Task<IEnumerable<MessageReadDto>> GetChatHistoryAsync(string currentUserId, string? targetUserId, Guid? groupId, int page = 1)
        {
            var query = _unitOfWork.GetRepository<Message>().GetQueryable().AsNoTracking().Where(m => !m.IsDeleted);

            if (groupId.HasValue)
                query = query.Where(m => m.GroupId == groupId);
            else
                query = query.Where(m => (m.SenderId == currentUserId && m.ReceiverId == targetUserId) ||
                                         (m.SenderId == targetUserId && m.ReceiverId == currentUserId));

            return await query.OrderByDescending(m => m.SentAt).Skip((page - 1) * 20).Take(20)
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
        }

        public async Task<bool> EditMessageAsync(Guid messageId, string newContent, string senderId)
        {
            var message = await _unitOfWork.GetRepository<Message>().GetQueryable()
                .FirstOrDefaultAsync(m => m.Id == messageId && m.SenderId == senderId);

            if (message == null || (DateTime.UtcNow - message.SentAt).TotalMinutes > 15) return false;

            message.Content = newContent;
            message.IsEdited = true;
            message.UpdatedAt = DateTime.UtcNow;

            return await _unitOfWork.CompleteAsync() > 0;
        }

        public async Task<bool> DeleteMessageAsync(Guid messageId, string userId)
        {
            var message = await _unitOfWork.GetRepository<Message>().GetQueryable()
                .FirstOrDefaultAsync(m => m.Id == messageId && m.SenderId == userId);

            if (message == null) return false;

            message.IsDeleted = true;
            message.DeletedAt = DateTime.UtcNow;

            return await _unitOfWork.CompleteAsync() > 0;
        }

        #endregion

        #region 3. Presence & Status Updates

        public async Task MarkAsSeenAsync(string currentUserId, string? senderId, Guid? groupId)
        {
            var query = _unitOfWork.GetRepository<Message>().GetQueryable()
                .Where(m => m.Status != MessageStatus.Seen);

            if (groupId.HasValue)
                query = query.Where(m => m.GroupId == groupId && m.SenderId != currentUserId);
            else
                query = query.Where(m => m.SenderId == senderId && m.ReceiverId == currentUserId);

            // Using ExecuteUpdateAsync directly via IQueryable for massive performance
            await query.ExecuteUpdateAsync(s => s
                .SetProperty(m => m.Status, MessageStatus.Seen)
                .SetProperty(m => m.SeenAt, DateTime.UtcNow));
        }

        public async Task UpdateMessageStatusAsync(Guid messageId, int status)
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

        public async Task UpdateUserPresenceAsync(string userId, bool isOnline)
        {
            var user = await _unitOfWork.GetRepository<AppUser>().GetByIdAsync(userId);
            if (user != null)
            {
                user.IsOnline = isOnline;
                user.LastSeen = DateTime.UtcNow;
                await _unitOfWork.CompleteAsync();
            }
        }

        public async Task<IEnumerable<Guid>> GetUserGroupIdsAsync(string userId)
        {
            return await _unitOfWork.GetRepository<ChatGroupMember>().GetQueryable()
                .AsNoTracking()
                .Where(gm => gm.UserId == userId)
                .Select(gm => gm.GroupId)
                .ToListAsync();
        }

        #endregion

        public async Task<Guid> CreateGroupAsync(ChatGroupCreateDto dto, string adminId)
        {
            string? photo = null;
            if (dto.GroupPhoto != null)
                photo = await _cloudinaryService.UploadImageAsync(dto.GroupPhoto);

            var group = new ChatGroup
            {
                Title = dto.Title,
                Description = dto.Description,
                GroupPhotoUrl = photo,
                AdminId = adminId,
                //Visibility = dto.Visibility
            };

            var groupRepo = _unitOfWork.GetRepository<ChatGroup>();
            await groupRepo.AddAsync(group);

            group.Members.Add(new ChatGroupMember { UserId = adminId, IsAdmin = true });
            foreach (var id in dto.MemberIds)
                group.Members.Add(new ChatGroupMember { UserId = id });

            await _unitOfWork.CompleteAsync();
            return group.Id;
        }
    }
}