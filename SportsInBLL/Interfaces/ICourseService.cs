using SportsInBLL.DTOs;
using SportsInBLL.DTOs.Courses;
using SportsInBLL.DTOs.Shared;

namespace SportsInBLL.Interfaces
{
    public interface ICourseService
    {
        // Manage Courses and lessons
        Task<AuthResponseDto> CreateCourseAsync(CourseFormDto dto, string creatorId);
        Task<AuthResponseDto> AddLessonAsync(Guid courseId, LessonFormDto dto, string currentUserId);
        Task<AuthResponseDto> UpdateCourseAsync(Guid id, CourseFormDto dto, string currentUserId);
        Task<AuthResponseDto> DeleteCourseAsync(Guid id, string currentUserId);
        Task<AuthResponseDto> UpdateLessonAsync(Guid lessonId, LessonFormDto dto, string currentUserId);
        Task<AuthResponseDto> DeleteLessonAsync(Guid lessonId, string currentUserId);


        // Gets and Search
        Task<PagedResultDto<CourseResponseDto>> GetEnrolledCoursesAsync(
            string userId,
            string? searchTerm = null,
            int? sportTypeId = null,
            int pageNumber = 1,
            int pageSize = 10);
        Task<PagedResultDto<CourseResponseDto>> GetAvailableCoursesAsync(
            string userId,
            string? searchTerm = null,
            int? sportTypeId = null,
            int pageNumber = 1,
            int pageSize = 10);
        Task<PagedResultDto<CourseResponseDto>> GetCreatedCoursesAsync(
            string targetUserId,
            string currentUserId,
            string? searchTerm = null,
            int? sportTypeId = null,
            int pageNumber = 1,
            int pageSize = 10);
        Task<CourseResponseDto> GetCourseDetailsAsync(Guid courseId, string currentUserId);
        Task<IEnumerable<LessonResponseDto>> GetCourseLessonsAsync(Guid courseId, string currentUserId);
        Task<IEnumerable<EnrolledUserResponseDto>> GetEnrolledUsersAsync(Guid courseId);

        // Progress and Revenue
        Task<AuthResponseDto> UpdateUserProgressAsync(Guid lessonId, double watchedTime, bool isWatched, double zoomScale, string userId);
        //Task<RevenueReportDto> GetRevenueReportAsync(int month, int year, string creatorId);
        Task<RevenueReportDto> GetCourseRevenueReportAsync(Guid courseId, int month, int year, string creatorId);

        //Enroll and Uneroll
        Task<AuthResponseDto> EnrollInCourseAsync(Guid courseId, string userId);
        Task<AuthResponseDto> UnenrollFromCourseAsync(Guid courseId, string userId);
    }
}
