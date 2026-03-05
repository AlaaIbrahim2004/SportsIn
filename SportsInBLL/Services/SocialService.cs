using Microsoft.EntityFrameworkCore;
using SportsInBLL.DTOs.Profile_DTOs;
using SportsInBLL.DTOs.Shared;
using SportsInBLL.Interfaces;
using SportsInDAL.Data.Entities.Profile;
using SportsInDAL.Repositories;
using SportsInDAL.Repositories.Interfaces;
using System;
using System.Threading.Tasks;

namespace SportsInBLL.Services
{
    /// <summary>
    /// Service implementation for managing user relationships (Follows and Connections).
    /// Uses Unit of Work and Repository patterns for data access.
    /// </summary>
    public class SocialService : ISocialService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SocialService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResultDto<UserConnectionDto>> GetAllConnectionsRequestsAsync(string userId,int pageNumber,int pageSize)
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
                    return await _unitOfWork.CompleteAsync() > 0;
                }

                // Action: Follow
                var newFollow = new UserFollower
                {
                    ObserverId = observerId,
                    TargetId = targetId,
                    CreatedAt = DateTime.UtcNow
                };

                await _unitOfWork.GetRepository<UserFollower>().AddAsync(newFollow);
                return await _unitOfWork.CompleteAsync() > 0;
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
                return await _unitOfWork.CompleteAsync() > 0;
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

                return await _unitOfWork.CompleteAsync() > 0;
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
                return await _unitOfWork.CompleteAsync() > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        #endregion
    }
}