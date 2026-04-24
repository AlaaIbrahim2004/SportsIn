using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SportsInBLL.DTOs;
using SportsInBLL.DTOs.Courses;
using SportsInBLL.DTOs.Shared;
using SportsInBLL.Interfaces;
using SportsInDAL.Data.Entities;
using SportsInDAL.Data.Entities.Courses;
using SportsInDAL.Data.Entities.Enums;
using SportsInDAL.Data.Entities.Enums.Notifications;
using SportsInDAL.Data.Entities.Profile;
using SportsInDAL.Repositories;

namespace SportsInBLL.Services
{
    public class CourseService : ICourseService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICloudinaryService _cloudinary;
        private readonly INotificationService _notificationService;
        private readonly IRecommendationService _recommendationService;

        //public CourseService(IUnitOfWork unitOfWork, IMapper mapper, ICloudinaryService cloudinary,
        //    INotificationService notificationService)
        public CourseService(IUnitOfWork unitOfWork, IMapper mapper, ICloudinaryService cloudinary, INotificationService notificationService, IRecommendationService recommendationService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cloudinary = cloudinary;
            _notificationService = notificationService;
            _recommendationService = recommendationService;
        }

        public async Task<AuthResponseDto> CreateCourseAsync(CourseFormDto dto, string creatorId)
        {
            // 1. Map DTO to Entity
            var course = _mapper.Map<Course>(dto);
            course.AppUserId = creatorId; // Assign the creator's ID

            // 2. Handle Image Upload via Cloudinary
            if (dto.ThumbnailFile != null)
            {
                if (!dto.ThumbnailFile.ContentType.Contains("image"))
                {
                    return AuthResponseDto.Failure("The thumbnail file must be an image.");
                }
                course.ThumbnailUrl = await _cloudinary.UploadImageAsync(dto.ThumbnailFile);
            }

            // --- بداية إضافة الـ Labels الخاصة بـ Gorse ---
            string sportName = Enum.GetName(typeof(SportType), dto.SportTypeId) ?? "General";

            string priceLabel;
            if (dto.Price == 0) priceLabel = "Price_Free";
            else if (dto.Price <= 500) priceLabel = "Price_Low";
            else if (dto.Price <= 2000) priceLabel = "Price_Medium";
            else priceLabel = "Price_High";

            var labels = new List<string>
            {
                "course",
                $"{sportName}",
                priceLabel,
                $"Creator_{creatorId}",
                "Video"
            };

            course.GorseLabels = string.Join(",", labels);
            // --- نهاية إضافة الـ Labels ---

            // 3. Add to Database
            await _unitOfWork.GetRepository<Course>().AddAsync(course);

            // 4. Log Activity for Recommendation System
            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                ActionType = ActivityAction.Create,
                EntityType = ActivityEntity.Course,
                EntityId = course.Id.ToString(),
                AppUserId = creatorId,
                AdditionalInfo = $"New Course created: {course.Title}"
            });

            // 5. Save Changes
            var result = await _unitOfWork.CompleteAsync();
            if (result > 0)
            {
                await _recommendationService.SyncItemAsync(
                itemId: course.Id.ToString(),
                categories: new List<string> { "course" },
                labels: labels,
                isHidden: false
                );
                // return AuthResponseDto.Success("Course created successfully!");
            }
            if (result > 0)
            {
                // Fetch all IDs of users following this coach
                var followerIds = await _unitOfWork.GetRepository<UserFollower>().GetQueryable()
                    .Where(f => f.TargetId == creatorId)
                    .Select(f => f.ObserverId)
                    .ToListAsync();

                // If there are followers, send them a notification at once
                if (followerIds.Any())
                {
                    await _notificationService.SendNotificationAsync(
                        receiverIds: followerIds,
                        senderId: creatorId,
                        title: "New Course Alert",
                        body: $"Published a new course: {course.Title}",
                        type: NotificationType.CoursePublished,
                        relatedEntityId: course.Id.ToString() // For the mobile app to open course details
                    );
                }
                return AuthResponseDto.Success("Course created successfully!");
            }
            return AuthResponseDto.Failure("Failed to create the course.");
        }

        public async Task<AuthResponseDto> AddLessonAsync(Guid courseId, LessonFormDto dto, string currentUserId)
        {
            var course = await _unitOfWork.GetRepository<Course>()
                .GetQueryable()
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course == null)
            {
                return AuthResponseDto.Failure("Course not found.");
            }

            if (course.AppUserId != currentUserId)
            {
                return AuthResponseDto.Failure("Unauthorized: You are not the owner of this course.");
            }

            if (dto.VideoFile == null || !dto.VideoFile.ContentType.Contains("video"))
            {
                return AuthResponseDto.Failure("Please upload a valid video file.");
            }

            string videoUrl = await _cloudinary.UploadVideoAsync(dto.VideoFile);

            var lesson = _mapper.Map<Lesson>(dto);
            lesson.CourseId = courseId;
            lesson.VideoUrl = videoUrl;
            lesson.Duration = dto.Duration;
            lesson.AppUserId = currentUserId;

            await _unitOfWork.GetRepository<Lesson>().AddAsync(lesson);

            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                ActionType = ActivityAction.Add,
                EntityType = ActivityEntity.Lesson,
                EntityId = lesson.Id.ToString(),
                ParentEntityId = courseId.ToString(),
                AppUserId = currentUserId,
                AdditionalInfo = $"New Lesson added: {lesson.Title} to Course: {course.Title}"
            });

            var result = await _unitOfWork.CompleteAsync();

            if (result > 0)
            {
                // 1. Get all IDs of enrolled students for this course
                var enrolledStudentIds = await _unitOfWork.GetRepository<Enrollment>().GetQueryable()
                    .Where(e => e.CourseId == courseId)
                    .Select(e => e.AppUserId)
                    .ToListAsync();

                // 2. If there are enrolled students, send them a notification at once
                if (enrolledStudentIds.Any())
                {
                    await _notificationService.SendNotificationAsync(
                        receiverIds: enrolledStudentIds,
                        senderId: currentUserId, // Sender is the coach owning the course
                        title: "New Lesson Added!",
                        body: $"A new lesson '{lesson.Title}' was added to '{course.Title}'.",
                        type: NotificationType.CourseLessonAdded,
                        relatedEntityId: courseId.ToString() // For the mobile app to open the course screen on click
                    );
                }

                return AuthResponseDto.Success("Lesson uploaded and added successfully!");
            }

            return AuthResponseDto.Failure("Failed to save the lesson.");
        }



        public async Task<AuthResponseDto> UpdateCourseAsync(Guid id, CourseFormDto dto, string currentUserId)
        {
            var repo = _unitOfWork.GetRepository<Course>();
            var course = await repo.GetByIdAsync(id);

            if (course == null || course.AppUserId != currentUserId)
            {
                return AuthResponseDto.Failure("Unauthorized or Course not found.");
            }

            // هنا الداتا الجديدة بتنزل في الأوبجيكت بتاع الكورس
            _mapper.Map(dto, course);

            if (dto.ThumbnailFile != null)
            {
                if (!dto.ThumbnailFile.ContentType.Contains("image"))
                {
                    return AuthResponseDto.Failure("The thumbnail must be an image.");
                }
                course.ThumbnailUrl = await _cloudinary.UploadImageAsync(dto.ThumbnailFile);
            }

            course.UpdatedAt = DateTime.UtcNow;

            // --- بداية تحديث الـ Labels الخاصة بـ Gorse بناءً على الداتا الجديدة ---

            // 1. استخراج اسم الرياضة من الـ enum
            string sportName = Enum.GetName(typeof(SportType), dto.SportTypeId) ?? "General";

            // 2. تحديد الشريحة السعرية الجديدة
            string priceLabel;
            if (dto.Price == 0) priceLabel = "Price_Free";
            else if (dto.Price <= 500) priceLabel = "Price_Low";
            else if (dto.Price <= 2000) priceLabel = "Price_Medium";
            else priceLabel = "Price_High";

            // 3. تجميع الـ Labels (استخدمنا currentUserId كـ Creator عشان هو صاحب الكورس)
            var labels = new List<string>
            {
                "course",
                $"{sportName}",
                priceLabel,
                $"Creator_{currentUserId}",
                "Video"
            };

            // 4. حفظها في الكيان
            course.GorseLabels = string.Join(",", labels);

            // --- نهاية تحديث الـ Labels ---

            repo.Update(course);

            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                ActionType = ActivityAction.Edit,
                EntityType = ActivityEntity.Course,
                EntityId = id.ToString(),
                AppUserId = currentUserId
            });

            var result = await _unitOfWork.CompleteAsync();
            if (result > 0)
            {
                await _recommendationService.SyncItemAsync(
                itemId: id.ToString(),
                categories: new List<string> { "course" },
                labels: labels,
                isHidden: false
                );
                return AuthResponseDto.Success("Course updated successfully!");
            }
            else
            {
                return AuthResponseDto.Failure("Could not update course.");
            }

        }


        public async Task<AuthResponseDto> DeleteCourseAsync(Guid id, string currentUserId)
        {
            var repo = _unitOfWork.GetRepository<Course>();
            var course = await repo.GetByIdAsync(id);

            if (course == null || course.AppUserId != currentUserId)
            {
                return AuthResponseDto.Failure("Unauthorized or Course not found.");
            }

            course.IsDeleted = true;
            course.DeletedAt = DateTime.UtcNow;

            repo.Update(course);

            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                ActionType = ActivityAction.Delete,
                EntityType = ActivityEntity.Course,
                EntityId = id.ToString(),
                AppUserId = currentUserId
            });

            var result = await _unitOfWork.CompleteAsync();

            if (result > 0)
            {
                await _recommendationService.SyncItemAsync(
                itemId: id.ToString(),
                categories: new List<string> { "course" },
                labels: new List<string>(),
                isHidden: true
                );

                await _notificationService.DeleteRelatedNotificationsAsync(id.ToString(), NotificationType.CoursePublished, null);

                await _notificationService.DeleteRelatedNotificationsAsync(id.ToString(), NotificationType.CoursePurchased, null);

                await _notificationService.DeleteRelatedNotificationsAsync(id.ToString(), NotificationType.CourseLessonAdded, null);

                return AuthResponseDto.Success("Course deleted successfully!");
            }
            else
            {
                return AuthResponseDto.Failure("Could not delete course.");
            }

        }


        public async Task<AuthResponseDto> UpdateLessonAsync(Guid lessonId, LessonFormDto dto, string currentUserId)
        {
            var repo = _unitOfWork.GetRepository<Lesson>();
            var lesson = await repo.GetQueryable()
                .Include(l => l.Course)
                .FirstOrDefaultAsync(l => l.Id == lessonId);

            if (lesson == null || lesson.Course.AppUserId != currentUserId)
            {
                return AuthResponseDto.Failure("Unauthorized or Lesson not found.");
            }

            _mapper.Map(dto, lesson);

            if (dto.VideoFile != null)
            {
                if (!dto.VideoFile.ContentType.Contains("video"))
                    return AuthResponseDto.Failure("Please upload a valid video file.");

                lesson.VideoUrl = await _cloudinary.UploadVideoAsync(dto.VideoFile);
                lesson.Duration = dto.Duration;
            }

            lesson.UpdatedAt = DateTime.UtcNow;

            repo.Update(lesson);

            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                ActionType = ActivityAction.Edit,
                EntityType = ActivityEntity.Lesson,
                EntityId = lessonId.ToString(),
                ParentEntityId = lesson.CourseId.ToString(),
                AppUserId = currentUserId
            });

            var result = await _unitOfWork.CompleteAsync();
            return result > 0 ? AuthResponseDto.Success("Lesson updated successfully!") : AuthResponseDto.Failure("Update failed.");
        }


        public async Task<AuthResponseDto> DeleteLessonAsync(Guid lessonId, string currentUserId)
        {
            var repo = _unitOfWork.GetRepository<Lesson>();
            var lesson = await repo.GetQueryable()
                .Include(l => l.Course)
                .FirstOrDefaultAsync(l => l.Id == lessonId);

            if (lesson == null || lesson.Course.AppUserId != currentUserId)
            {
                return AuthResponseDto.Failure("Unauthorized or Lesson not found.");
            }

            lesson.IsDeleted = true;
            lesson.DeletedAt = DateTime.UtcNow;

            repo.Update(lesson);

            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                ActionType = ActivityAction.Delete,
                EntityType = ActivityEntity.Lesson,
                EntityId = lessonId.ToString(),
                ParentEntityId = lesson.CourseId.ToString(),
                AppUserId = currentUserId
            });

            var result = await _unitOfWork.CompleteAsync();
            return result > 0 ? AuthResponseDto.Success("Lesson deleted successfully!") : AuthResponseDto.Failure("Deletion failed.");
        }


        public async Task<PagedResultDto<CourseResponseDto>> GetEnrolledCoursesAsync(
    string userId, string? searchTerm = null, int? sportTypeId = null, int pageNumber = 1, int pageSize = 10)
        {
            var query = _unitOfWork.GetRepository<Enrollment>().GetQueryable()
                .Where(e => e.AppUserId == userId);

            // search and filter
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(e => e.Course.Title.Contains(searchTerm) || e.Course.Description.Contains(searchTerm));
                await LogSearchActivity(userId, searchTerm);
            }

            if (sportTypeId.HasValue)
                query = query.Where(e => e.Course.SportTypeId == sportTypeId);

            var totalCount = await query.CountAsync();

            // Projection 
            var courseDtos = await query
                .OrderByDescending(e => e.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new CourseResponseDto
                {
                    Id = e.CourseId,
                    Title = e.Course.Title,
                    ThumbnailUrl = e.Course.ThumbnailUrl,
                    Price = e.Course.Price,
                    IsEnrolled = true,

                    IsOwner = e.Course.AppUserId == userId,

                    TotalDurationHours = e.Course.Lessons.Sum(l => l.Duration) / 3600.0,

                    EnrolledUsersCount = e.Course.Enrollments.Count,

                    Progress = e.Course.Lessons.Count == 0 ? 0 :
                               (double)e.Course.Lessons.Count(l => l.UserProgresses.Any(p => p.AppUserId == userId && p.IsWatched))
                               / e.Course.Lessons.Count * 100,

                    LessonsCount = e.Course.Lessons.Count,
                    Owner = new UserSummaryDto
                    {
                        UserId = e.Course.AppUserId,
                        FullName = e.Course.AppUser.Name.FirstName + " " + e.Course.AppUser.Name.SecondName
                    }
                })
                .ToListAsync();

            return new PagedResultDto<CourseResponseDto> { Items = courseDtos, TotalCount = totalCount, PageNumber = pageNumber, PageSize = pageSize };
        }


        //    public async Task<PagedResultDto<CourseResponseDto>> GetAvailableCoursesAsync(
        //string userId, string? searchTerm = null, int? sportTypeId = null, int pageNumber = 1, int pageSize = 10)
        //    {
        //        var enrolledCourseIds = await _unitOfWork.GetRepository<Enrollment>().GetQueryable()
        //            .Where(e => e.AppUserId == userId)
        //            .Select(e => e.CourseId)
        //            .ToListAsync();

        //        var query = _unitOfWork.GetRepository<Course>().GetQueryable()
        //            .Where(c => c.AppUserId != userId && !enrolledCourseIds.Contains(c.Id));

        //        if (!string.IsNullOrWhiteSpace(searchTerm))
        //        {
        //            query = query.Where(c => c.Title.Contains(searchTerm) || c.Description.Contains(searchTerm));
        //            await LogSearchActivity(userId, searchTerm);
        //        }

        //        if (sportTypeId.HasValue)
        //            query = query.Where(c => c.SportTypeId == sportTypeId);

        //        var totalCount = await query.CountAsync();

        //        // Projection 
        //        var items = await query
        //            .OrderByDescending(c => c.CreatedAt)
        //            .Skip((pageNumber - 1) * pageSize)
        //            .Take(pageSize)
        //            .Select(c => new CourseResponseDto
        //            {
        //                Id = c.Id,
        //                Title = c.Title,
        //                Description = c.Description,
        //                Price = c.Price,
        //                ThumbnailUrl = c.ThumbnailUrl,
        //                CreatedAt = c.CreatedAt,
        //                SportTypeId = c.SportTypeId,

        //                IsEnrolled = false,
        //                IsOwner = false,
        //                Progress = 0,

        //                TotalDurationHours = c.Lessons.Sum(l => l.Duration) / 3600.0,
        //                EnrolledUsersCount = c.Enrollments.Count,
        //                LessonsCount = c.Lessons.Count,

        //                Owner = new UserSummaryDto
        //                {
        //                    UserId = c.AppUserId,
        //                    FullName = c.AppUser.Name.FirstName + " " + c.AppUser.Name.SecondName,
        //                    ProfilePictureUrl = c.AppUser.ProfilePicture
        //                }
        //            })
        //            .ToListAsync();

        //        return new PagedResultDto<CourseResponseDto> { Items = items, TotalCount = totalCount, PageNumber = pageNumber, PageSize = pageSize };
        //    }

        public async Task<PagedResultDto<CourseResponseDto>> GetAvailableCoursesAsync(
   string userId, string? searchTerm = null, int? sportTypeId = null, int pageNumber = 1, int pageSize = 10)
        {
            // 1. نجيب الكورسات اللي اليوزر مشترك فيها عشان نستبعدها
            var enrolledCourseIds = await _unitOfWork.GetRepository<Enrollment>().GetQueryable()
                .Where(e => e.AppUserId == userId)
                .Select(e => e.CourseId)
                .ToListAsync();

            bool isBrowsing = string.IsNullOrWhiteSpace(searchTerm) && (!sportTypeId.HasValue || sportTypeId <= 0);
            List<string> gorseIds = new List<string>();
            int offset = (pageNumber - 1) * pageSize;

            // 2. نجيب IDs من جورس لو بيتصفح عادي
            if (isBrowsing)
            {
                if (!string.IsNullOrEmpty(userId))
                {
                    gorseIds = await _recommendationService.GetRecommendationsAsync(userId, "course", pageSize, offset);
                }

                if (gorseIds == null || !gorseIds.Any())
                {
                    gorseIds = await _recommendationService.GetPopularAsync("course", pageSize, offset);
                }
            }

            var query = _unitOfWork.GetRepository<Course>().GetQueryable()
                .Where(c => c.AppUserId != userId && !enrolledCourseIds.Contains(c.Id));

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(c => c.Title.Contains(searchTerm) || c.Description.Contains(searchTerm));
                await LogSearchActivity(userId, searchTerm);
            }

            if (sportTypeId.HasValue)
                query = query.Where(c => c.SportTypeId == sportTypeId);

            var totalCount = await query.CountAsync();
            List<CourseResponseDto> items;

            if (gorseIds != null && gorseIds.Any())
            {
                var recommendedGuids = gorseIds
                    .Select(id => id.Replace("course_", ""))
                    .Where(id => Guid.TryParse(id, out _))
                    .Select(Guid.Parse)
                    .ToList();

                var dbItems = await query
                    .Where(c => recommendedGuids.Contains(c.Id))
                    .Select(c => new CourseResponseDto
                    {
                        Id = c.Id,
                        Title = c.Title,
                        Description = c.Description,
                        Price = c.Price,
                        ThumbnailUrl = c.ThumbnailUrl,
                        CreatedAt = c.CreatedAt,
                        SportTypeId = c.SportTypeId,
                        IsEnrolled = false,
                        IsOwner = false,
                        Progress = 0,
                        TotalDurationHours = c.Lessons.Sum(l => l.Duration) / 3600.0,
                        EnrolledUsersCount = c.Enrollments.Count,
                        LessonsCount = c.Lessons.Count,
                        Owner = new UserSummaryDto
                        {
                            UserId = c.AppUserId,
                            FullName = c.AppUser.Name.FirstName + " " + c.AppUser.Name.SecondName,
                            ProfilePictureUrl = c.AppUser.ProfilePicture
                        }
                    }).ToListAsync();

                items = dbItems.OrderBy(c => recommendedGuids.IndexOf(c.Id)).ToList();
            }
            else
            {

                items = await query
               .OrderByDescending(c => c.CreatedAt)
               .Skip((pageNumber - 1) * pageSize)
               .Take(pageSize)
               .Select(c => new CourseResponseDto
               {
                   Id = c.Id,
                   Title = c.Title,
                   Description = c.Description,
                   Price = c.Price,
                   ThumbnailUrl = c.ThumbnailUrl,
                   CreatedAt = c.CreatedAt,
                   SportTypeId = c.SportTypeId,

                   IsEnrolled = false,
                   IsOwner = false,
                   Progress = 0,

                   TotalDurationHours = c.Lessons.Sum(l => l.Duration) / 3600.0,
                   EnrolledUsersCount = c.Enrollments.Count,
                   LessonsCount = c.Lessons.Count,

                   Owner = new UserSummaryDto
                   {
                       UserId = c.AppUserId,
                       FullName = c.AppUser.Name.FirstName + " " + c.AppUser.Name.SecondName,
                       ProfilePictureUrl = c.AppUser.ProfilePicture
                   }
               })
               .ToListAsync();
            }
            // Projection 

            return new PagedResultDto<CourseResponseDto> { Items = items, TotalCount = totalCount, PageNumber = pageNumber, PageSize = pageSize };
        }

        // Helper 
        private async Task LogSearchActivity(string userId, string term)
        {
            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                ActionType = ActivityAction.Search,
                EntityType = ActivityEntity.Course,
                AdditionalInfo = term,
                AppUserId = userId
            });
            await _unitOfWork.CompleteAsync();
        }


        public async Task<PagedResultDto<CourseResponseDto>> GetCreatedCoursesAsync(
          string targetUserId,
            string currentUserId, string? searchTerm = null,
            int? sportTypeId = null, int pageNumber = 1, int pageSize = 10)
        {
            var query = _unitOfWork.GetRepository<Course>().GetQueryable()
                .Where(c => c.AppUserId == targetUserId);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(c => c.Title.Contains(searchTerm) || c.Description.Contains(searchTerm));

                await LogSearchActivity(currentUserId, searchTerm);
            }

            if (sportTypeId.HasValue)
                query = query.Where(c => c.SportTypeId == sportTypeId);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new CourseResponseDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    Price = c.Price,
                    ThumbnailUrl = c.ThumbnailUrl,
                    CreatedAt = c.CreatedAt,

                    IsOwner = c.AppUserId == currentUserId,
                    IsEnrolled = c.Enrollments.Any(e => e.AppUserId == currentUserId),

                    Progress = c.AppUserId == currentUserId ? 100 :
                       (c.Lessons.Count == 0 ? 0 :
                       (double)c.Lessons.Count(l => l.UserProgresses.Any(p => p.AppUserId == currentUserId && p.IsWatched))
                       / c.Lessons.Count * 100),

                    TotalDurationHours = c.Lessons.Sum(l => l.Duration) / 3600.0,
                    EnrolledUsersCount = c.Enrollments.Count,
                    LessonsCount = c.Lessons.Count,

                    Owner = new UserSummaryDto
                    {
                        UserId = c.AppUserId,
                        FullName = c.AppUser.Name.FirstName + " " + c.AppUser.Name.SecondName,
                        ProfilePictureUrl = c.AppUser.ProfilePicture
                    }
                })
                .ToListAsync();

            return new PagedResultDto<CourseResponseDto> { Items = items, TotalCount = totalCount, PageNumber = pageNumber, PageSize = pageSize };
        }


        public async Task<CourseResponseDto> GetCourseDetailsAsync(Guid courseId, string currentUserId)
        {
            var courseDto = await _unitOfWork.GetRepository<Course>().GetQueryable()
                .Where(c => c.Id == courseId)
                .Select(c => new CourseResponseDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    Price = c.Price,
                    ThumbnailUrl = c.ThumbnailUrl,
                    CreatedAt = c.CreatedAt,
                    SportTypeId = c.SportTypeId,

                    IsOwner = c.AppUserId == currentUserId,
                    IsEnrolled = c.Enrollments.Any(e => e.AppUserId == currentUserId),

                    TotalDurationHours = c.Lessons.Sum(l => l.Duration) / 3600.0,
                    EnrolledUsersCount = c.Enrollments.Count,
                    LessonsCount = c.Lessons.Count,

                    Progress = c.Lessons.Count == 0 ? 0 :
                               (double)c.Lessons.Count(l => l.UserProgresses.Any(p => p.AppUserId == currentUserId && p.IsWatched))
                               / c.Lessons.Count * 100,

                    Owner = new UserSummaryDto
                    {
                        UserId = c.AppUserId,
                        FullName = c.AppUser.Name.FirstName + " " + c.AppUser.Name.SecondName,
                        ProfilePictureUrl = c.AppUser.ProfilePicture
                    }
                })
                .FirstOrDefaultAsync();

            if (courseDto == null) return null!;

            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                ActionType = ActivityAction.View,
                EntityType = ActivityEntity.Course,
                EntityId = courseId.ToString(),
                AppUserId = currentUserId
            });
            if (!courseDto.IsOwner)
            {
                await _recommendationService.SendFeedbackAsync(
                feedbackType: "View",
                userId: currentUserId,
                itemId: courseId.ToString(),
                entityType: ActivityEntity.Course,
                actionType: ActivityAction.View
                );
            }
            await _unitOfWork.CompleteAsync();

            return courseDto;
        }


        public async Task<IEnumerable<LessonResponseDto>> GetCourseLessonsAsync(Guid courseId, string currentUserId)
        {
            var lessons = await _unitOfWork.GetRepository<Lesson>().GetQueryable()
                .Where(l => l.CourseId == courseId)
                .OrderBy(l => l.Order)
                .Select(l => new LessonResponseDto
                {
                    Id = l.Id,
                    Title = l.Title,
                    Description = l.Description,
                    VideoUrl = l.VideoUrl,
                    Duration = l.Duration,
                    Order = l.Order,

                    IsWatched = l.UserProgresses
                        .Any(p => p.AppUserId == currentUserId && p.IsWatched),

                    WatchedTime = l.UserProgresses
                        .Where(p => p.AppUserId == currentUserId)
                        .Select(p => p.WatchedTime)
                        .FirstOrDefault(), // 0 if not found

                    VideoZoomScale = l.UserProgresses
                        .Where(p => p.AppUserId == currentUserId)
                        .Select(p => p.VideoZoomScale)
                        .FirstOrDefault() == 0 ? 1.0 : l.UserProgresses
                            .Where(p => p.AppUserId == currentUserId)
                            .Select(p => p.VideoZoomScale)
                            .FirstOrDefault()
                })
                .ToListAsync();

            if (lessons.Any())
            {
                await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
                {
                    ActionType = ActivityAction.View,
                    EntityType = ActivityEntity.Lesson,
                    ParentEntityId = courseId.ToString(),
                    AppUserId = currentUserId,
                    AdditionalInfo = $"Accessed lessons for course: {courseId}"
                });
                await _unitOfWork.CompleteAsync();
            }

            return lessons;
        }


        public async Task<IEnumerable<EnrolledUserResponseDto>> GetEnrolledUsersAsync(Guid courseId)
        {
            var query = _unitOfWork.GetRepository<Enrollment>().GetQueryable()
                .Where(e => e.CourseId == courseId);

            var enrolledUsers = await query
                .Select(e => new EnrolledUserResponseDto
                {
                    UserId = e.AppUserId,
                    FullName = e.AppUser.Name.FirstName + " " + e.AppUser.Name.SecondName,
                    ProfilePictureUrl = e.AppUser.ProfilePicture,
                    EnrolledAt = e.CreatedAt,

                    Progress = e.Course.Lessons.Count == 0 ? 0 :
                               (double)e.Course.Lessons.Count(l => l.UserProgresses.Any(p => p.AppUserId == e.AppUserId && p.IsWatched))
                               / e.Course.Lessons.Count * 100
                })
                .OrderByDescending(u => u.Progress)
                .ThenByDescending(u => u.EnrolledAt)
                .ToListAsync();

            return enrolledUsers;
        }



        public async Task<AuthResponseDto> UpdateUserProgressAsync(Guid lessonId, double watchedTime, bool isWatched, double zoomScale, string userId)
        {
            var data = await _unitOfWork.GetRepository<Lesson>().GetQueryable()
                .Where(l => l.Id == lessonId)
                .Select(l => new
                {
                    CourseId = l.CourseId,
                    Progress = l.UserProgresses.FirstOrDefault(p => p.AppUserId == userId)
                })
                .FirstOrDefaultAsync();

            if (data == null) return AuthResponseDto.Failure("Lesson not found.");

            var progress = data.Progress;
            bool isFirstTimeCompleting = false;

            if (progress == null)
            {
                progress = new UserLessonProgress
                {
                    AppUserId = userId,
                    LessonId = lessonId,
                    WatchedTime = watchedTime,
                    IsWatched = isWatched,
                    VideoZoomScale = zoomScale > 0 ? zoomScale : 1.0
                };
                await _unitOfWork.GetRepository<UserLessonProgress>().AddAsync(progress);
                if (isWatched) isFirstTimeCompleting = true;
            }
            else
            {
                if (isWatched && !progress.IsWatched) isFirstTimeCompleting = true;

                progress.WatchedTime = watchedTime;
                progress.IsWatched = isWatched;
                progress.VideoZoomScale = zoomScale > 0 ? zoomScale : 1.0;
                progress.UpdatedAt = DateTime.UtcNow;

                _unitOfWork.GetRepository<UserLessonProgress>().Update(progress);
            }

            if (isFirstTimeCompleting)
            {
                await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
                {
                    ActionType = ActivityAction.Complete,
                    EntityType = ActivityEntity.Lesson,
                    EntityId = lessonId.ToString(),
                    ParentEntityId = data.CourseId.ToString(),
                    AppUserId = userId,
                    AdditionalInfo = "Course Lesson First-Time Completion"
                });

                await _recommendationService.SendFeedbackAsync(
                feedbackType: "Complete",
                userId: userId,
                itemId: data.CourseId.ToString(),
                entityType: ActivityEntity.Course,
                actionType: ActivityAction.Complete
                );
            }

            var result = await _unitOfWork.CompleteAsync();
            return result > 0 ? AuthResponseDto.Success("Progress saved.") : AuthResponseDto.Failure("Error.");
        }

        /*
        public async Task<RevenueReportDto> GetRevenueReportAsync(int month, int year, string creatorId)
        {
            var totalAllTimeRevenue = await _unitOfWork.GetRepository<Enrollment>().GetQueryable()
                .Where(e => e.Course.AppUserId == creatorId)
                .SumAsync(e => e.PricePaid);

            // Fetch sales data for the specific month/year
            var salesData = await _unitOfWork.GetRepository<Enrollment>().GetQueryable()
                .Where(e => e.Course.AppUserId == creatorId &&
                            e.CreatedAt.Month == month &&
                            e.CreatedAt.Year == year)
                .Select(e => new { e.CreatedAt.Day, e.PricePaid })
                .ToListAsync();

            // Calculate Monthly Total
            decimal totalMonthlyRevenue = salesData.Sum(s => s.PricePaid);

            // Generate Weekly Breakdown using WeeklyRevenueDto
            var weeklyBreakdown = new List<WeeklyRevenueDto>
            {
                new WeeklyRevenueDto { WeekLabel = "Week 1", Revenue = salesData.Where(s => s.Day >= 1 && s.Day <= 7).Sum(s => s.PricePaid) },
                new WeeklyRevenueDto { WeekLabel = "Week 2", Revenue = salesData.Where(s => s.Day > 7 && s.Day <= 14).Sum(s => s.PricePaid) },
                new WeeklyRevenueDto { WeekLabel = "Week 3", Revenue = salesData.Where(s => s.Day > 14 && s.Day <= 21).Sum(s => s.PricePaid) },
                new WeeklyRevenueDto { WeekLabel = "Week 4", Revenue = salesData.Where(s => s.Day > 21).Sum(s => s.PricePaid) }
            };

            return new RevenueReportDto
            {
                TotalAllTimeRevenue = totalAllTimeRevenue,
                TotalMonthRevenue = totalMonthlyRevenue,
                WeeklyBreakdown = weeklyBreakdown,
                Month = month,
                Year = year
            };
        }
        */

        public async Task<RevenueReportDto> GetCourseRevenueReportAsync(Guid courseId, int month, int year, string creatorId)
        {
            // Calculate Total All-Time Revenue for THIS specific course
            // Filter by both CourseId and CreatorId for security
            var totalAllTimeRevenue = await _unitOfWork.GetRepository<Enrollment>().GetQueryable()
                .Where(e => e.CourseId == courseId && e.Course.AppUserId == creatorId)
                .SumAsync(e => e.PricePaid);

            // Fetch sales data for the specific course and time period
            var salesData = await _unitOfWork.GetRepository<Enrollment>().GetQueryable()
                .Where(e => e.CourseId == courseId &&
                            e.Course.AppUserId == creatorId &&
                            e.CreatedAt.Month == month &&
                            e.CreatedAt.Year == year)
                .Select(e => new { e.CreatedAt.Day, e.PricePaid })
                .ToListAsync();

            // Calculate Monthly Total for this course
            decimal totalMonthlyRevenue = salesData.Sum(s => s.PricePaid);

            // Generate Weekly Breakdown
            var weeklyBreakdown = new List<WeeklyRevenueDto>
            {
                new WeeklyRevenueDto { WeekLabel = "Week 1", Revenue = salesData.Where(s => s.Day >= 1 && s.Day <= 7).Sum(s => s.PricePaid) },
                new WeeklyRevenueDto { WeekLabel = "Week 2", Revenue = salesData.Where(s => s.Day > 7 && s.Day <= 14).Sum(s => s.PricePaid) },
                new WeeklyRevenueDto { WeekLabel = "Week 3", Revenue = salesData.Where(s => s.Day > 14 && s.Day <= 21).Sum(s => s.PricePaid) },
                new WeeklyRevenueDto { WeekLabel = "Week 4", Revenue = salesData.Where(s => s.Day > 21).Sum(s => s.PricePaid) }
            };

            return new RevenueReportDto
            {
                TotalAllTimeRevenue = totalAllTimeRevenue,
                TotalMonthRevenue = totalMonthlyRevenue,
                WeeklyBreakdown = weeklyBreakdown,
                Month = month,
                Year = year
            };
        }



        // Enroll user in a course after payment confirmation
        public async Task<AuthResponseDto> EnrollInCourseAsync(Guid courseId, string userId)
        {
            var enrollmentRepo = _unitOfWork.GetRepository<Enrollment>();

            // Check if the course exists and is not deleted
            var course = await _unitOfWork.GetRepository<Course>().GetByIdAsync(courseId);
            if (course == null)
                return AuthResponseDto.Failure("Course not found.");

            // Prevent the owner from enrolling in their own course
            if (course.AppUserId == userId)
                return AuthResponseDto.Failure("You are the creator of this course and cannot enroll as a student.");

            // Check if the user is already enrolled to prevent duplicates
            var isEnrolled = await enrollmentRepo.GetQueryable()
                .AnyAsync(e => e.CourseId == courseId && e.AppUserId == userId);

            if (isEnrolled)
                return AuthResponseDto.Failure("User is already enrolled in this course.");


            // Create the enrollment record
            var enrollment = new Enrollment
            {
                AppUserId = userId,
                CourseId = courseId,
                PricePaid = course.Price
            };

            await enrollmentRepo.AddAsync(enrollment);

            // Log the activity for the recommendation system
            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                ActionType = ActivityAction.Enroll,
                EntityType = ActivityEntity.Course,
                EntityId = courseId.ToString(),
                AppUserId = userId,
                AdditionalInfo = $"Enrolled Course: {course.Title}"
            });
            await _recommendationService.SendFeedbackAsync(
            feedbackType: "Enroll",
            userId: userId,
            itemId: courseId.ToString(),
            entityType: ActivityEntity.Course,
            actionType: ActivityAction.Enroll
            );
            var result = await _unitOfWork.CompleteAsync();
            if (result > 0)
            {
                await _notificationService.SendNotificationAsync(
                    receiverIds: new List<string> { course.AppUserId }, // The course owner is the receiver
                    senderId: userId,                                   // The person who purchased
                    title: "New Enrollment!",
                    body: "Someone just enrolled in your course.",
                    type: NotificationType.CoursePurchased,
                    relatedEntityId: courseId.ToString()
                );

                return AuthResponseDto.Success("Successfully enrolled!");
            }

            return AuthResponseDto.Failure("Error during enrollment.");
        }



        public async Task<AuthResponseDto> UnenrollFromCourseAsync(Guid courseId, string userId)
        {
            var enrollmentRepo = _unitOfWork.GetRepository<Enrollment>();

            // Find the enrollment record
            var enrollment = await enrollmentRepo.GetQueryable()
                .FirstOrDefaultAsync(e => e.CourseId == courseId && e.AppUserId == userId);

            if (enrollment == null)
                return AuthResponseDto.Failure("Enrollment record not found.");

            enrollment.IsDeleted = true;
            enrollment.DeletedAt = DateTime.UtcNow;

            enrollmentRepo.Update(enrollment);

            // Log the unenrollment
            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                ActionType = ActivityAction.Unenroll,
                EntityType = ActivityEntity.Course,
                EntityId = courseId.ToString(),
                AppUserId = userId,
                AdditionalInfo = "Unenrolled from course"
            });
            try
            {
                // هنمسح الفيدباك اللي نوعه enroll
                await _recommendationService.DeleteFeedbackAsync(
                    feedbackType: "Enroll",
                    userId: userId,
                    itemId: courseId.ToString(),
                    entityType: ActivityEntity.Course
                );
            }
            catch (Exception ex)
            {
                // بنعمل catch عشان لو جورس واقع، عملية إلغاء الاشتراك في السيستم الأساسي متضربش
                Console.WriteLine($"Failed to delete feedback from Gorse: {ex.Message}");
            }
            var result = await _unitOfWork.CompleteAsync();

            if (result > 0)
            {
                await _notificationService.DeleteRelatedNotificationsAsync(courseId.ToString(), NotificationType.CoursePurchased, userId);
            }
            return result > 0 ? AuthResponseDto.Success("Unenrolled successfully.") : AuthResponseDto.Failure("Error.");
        }


        // ... Other functions will be added here
    }
}
