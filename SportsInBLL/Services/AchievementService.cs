using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using SportsInBLL.DTOs;
using SportsInBLL.DTOs.Achievements;
using SportsInBLL.DTOs.Shared;
using SportsInBLL.Interfaces;
using SportsInDAL.Data.Entities;
using SportsInDAL.Data.Entities.Achievements;
using SportsInDAL.Data.Entities.Enums;
using SportsInDAL.Repositories;

namespace SportsInBLL.Services
{
    public class AchievementService : IAchievementService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICloudinaryService _cloudinary;

        public AchievementService(IUnitOfWork unitOfWork, IMapper mapper, ICloudinaryService cloudinary)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cloudinary = cloudinary;
        }


        public async Task<PagedResultDto<AchievementResponseDto>> GetAchievementsAsync(string userId, string? searchTerm, string? currentUserId, int pageNumber = 1, int pageSize = 10)
        {
            var query = _unitOfWork.GetRepository<Achievement>().GetQueryable()
                .Where(a => a.AppUserId == userId);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(a => a.Title.Contains(searchTerm) || a.Description.Contains(searchTerm));

                await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
                {
                    ActionType = ActivityAction.Search,
                    EntityType = ActivityEntity.Achievement,
                    AdditionalInfo = searchTerm,
                    AppUserId = currentUserId!
                });
            }

            var totalCount = await query.CountAsync();

            var items = await query.OrderByDescending(a => a.AchievementDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<AchievementResponseDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

            await _unitOfWork.CompleteAsync();

            return new PagedResultDto<AchievementResponseDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }


        public async Task<AchievementResponseDto> GetAchievementByIdAsync(Guid id, string? currentUserId)
        {
            var achievement = await _unitOfWork.GetRepository<Achievement>()
                .GetQueryable()
                .Where(a => a.Id == id)
                .ProjectTo<AchievementResponseDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            if (achievement != null)
            {
                await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
                {
                    ActionType = ActivityAction.View,
                    EntityType = ActivityEntity.Achievement,
                    EntityId = id.ToString(),
                    AppUserId = currentUserId!
                });
                await _unitOfWork.CompleteAsync();
            }

            return achievement!;
        }


        public async Task<AuthResponseDto> CreateAchievementAsync(AchievementDetailsFormDto dto, string currentUserId)
        {
            var achievement = _mapper.Map<Achievement>(dto);
            achievement.AppUserId = currentUserId;

            if (dto.MediaFile != null)
            {
                if (dto.MediaFile.ContentType.Contains("image"))
                    achievement.MediaUrl = await _cloudinary.UploadImageAsync(dto.MediaFile);
                else if (dto.MediaFile.ContentType.Contains("video"))
                    achievement.MediaUrl = await _cloudinary.UploadVideoAsync(dto.MediaFile);
            }

            await _unitOfWork.GetRepository<Achievement>().AddAsync(achievement);

            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                ActionType = ActivityAction.Create,
                EntityType = ActivityEntity.Achievement,
                EntityId = achievement.Id.ToString(),
                AppUserId = currentUserId
            });

            var result = await _unitOfWork.CompleteAsync();

            return result > 0
                ? AuthResponseDto.Success("Achievement added to your profile succesfully!")
                : AuthResponseDto.Failure("Could not save achievement.");
        }


        public async Task<AuthResponseDto> UpdateAchievementAsync(Guid id, AchievementDetailsFormDto dto, string currentUserId)
        {
            var repo = _unitOfWork.GetRepository<Achievement>();
            var achievement = await repo.GetByIdAsync(id);

            if (achievement == null || achievement.AppUserId != currentUserId)
                return AuthResponseDto.Failure("Unauthorized or Achievement not found.");

            _mapper.Map(dto, achievement);

            if (dto.MediaFile != null)
            {
                if (dto.MediaFile.ContentType.Contains("image"))
                    achievement.MediaUrl = await _cloudinary.UploadImageAsync(dto.MediaFile);
                else if (dto.MediaFile.ContentType.Contains("video"))
                    achievement.MediaUrl = await _cloudinary.UploadVideoAsync(dto.MediaFile);
            }

            achievement.UpdatedAt = DateTime.UtcNow;

            repo.Update(achievement);

            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                ActionType = ActivityAction.Edit,
                EntityType = ActivityEntity.Achievement,
                EntityId = id.ToString(),
                AppUserId = currentUserId
            });

            var result = await _unitOfWork.CompleteAsync();

            return result > 0
                ? AuthResponseDto.Success("Achievement updated succesfully!")
                : AuthResponseDto.Failure("Could not update achievement.");
        }


        public async Task<AuthResponseDto> DeleteAchievementAsync(Guid id, string currentUserId)
        {
            var repo = _unitOfWork.GetRepository<Achievement>();
            var achievement = await repo.GetByIdAsync(id);

            if (achievement == null || achievement.AppUserId != currentUserId)
                return AuthResponseDto.Failure("Unauthorized or Achievement not found.");

            achievement.IsDeleted = true; // Soft Delete
            achievement.DeletedAt = DateTime.UtcNow;

            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                ActionType = ActivityAction.Delete,
                EntityType = ActivityEntity.Achievement,
                EntityId = id.ToString(),
                AppUserId = currentUserId
            });

            var result = await _unitOfWork.CompleteAsync();

            return result > 0
                ? AuthResponseDto.Success("Achievement deleted succesfully!")
                : AuthResponseDto.Failure("Could not delete achievement.");
        }
    }
}