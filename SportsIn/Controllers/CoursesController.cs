using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsInBLL.DTOs;
using SportsInBLL.DTOs.Courses;
using SportsInBLL.Interfaces;

namespace SportsInPL.Controllers
{
    [Authorize] // General requirement: User must be logged in
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;

        // Constants for easy role management, matching SeedData
        private const string CreatorRoles = "Club,Coach,Institute,Admin";

        public CoursesController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        private string GetCurrentUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        #region Course & Lesson Management (Creators Only)

        /// <summary>
        /// Restricted to verified organizations and coaches
        /// </summary>
        [Authorize(Roles = CreatorRoles)]
        [HttpPost]
        [RequestSizeLimit(100_000_000)]
        public async Task<IActionResult> CreateCourse([FromForm] CourseFormDto model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _courseService.CreateCourseAsync(model, GetCurrentUserId());
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [Authorize(Roles = CreatorRoles)]
        [HttpPost("{courseId}/lessons")]
        [RequestSizeLimit(500_000_000)]
        public async Task<IActionResult> AddLesson(Guid courseId, [FromForm] LessonFormDto model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _courseService.AddLessonAsync(courseId, model, GetCurrentUserId());
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [Authorize(Roles = CreatorRoles)]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCourse(Guid id, [FromForm] CourseFormDto model)
        {
            var result = await _courseService.UpdateCourseAsync(id, model, GetCurrentUserId());
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [Authorize(Roles = CreatorRoles)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourse(Guid id)
        {
            var result = await _courseService.DeleteCourseAsync(id, GetCurrentUserId());
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [Authorize(Roles = CreatorRoles)]
        [HttpPut("lessons/{lessonId}")]
        [RequestSizeLimit(500_000_000)]
        public async Task<IActionResult> UpdateLesson(Guid lessonId, [FromForm] LessonFormDto model)
        {
            var result = await _courseService.UpdateLessonAsync(lessonId, model, GetCurrentUserId());
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [Authorize(Roles = CreatorRoles)]
        [HttpDelete("lessons/{lessonId}")]
        public async Task<IActionResult> DeleteLesson(Guid lessonId)
        {
            var result = await _courseService.DeleteLessonAsync(lessonId, GetCurrentUserId());
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        #endregion

        #region Retrieval & Search (Mixed Access)

        // Accessible by all authenticated users (Students/Players)
        [HttpGet("enrolled")]
        public async Task<IActionResult> GetEnrolledCourses(
            [FromQuery] string? searchTerm, [FromQuery] int? sportTypeId, [FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            var result = await _courseService.GetEnrolledCoursesAsync(GetCurrentUserId(), searchTerm, sportTypeId, page, size);
            return Ok(result);
        }

        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableCourses(
            [FromQuery] string? searchTerm, [FromQuery] int? sportTypeId, [FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            var result = await _courseService.GetAvailableCoursesAsync(GetCurrentUserId(), searchTerm, sportTypeId, page, size);
            return Ok(result);
        }

        /// <summary>
        /// Only creators can view the list of courses they've built
        /// </summary>
        [Authorize(Roles = CreatorRoles)]
        [HttpGet("created")]
        public async Task<IActionResult> GetCreatedCourses(
            [FromQuery] string? userId,
            [FromQuery] string? searchTerm,
            [FromQuery] int? sportTypeId,
            [FromQuery] int page = 1,
            [FromQuery] int size = 10)
        {
            var targetId = userId ?? GetCurrentUserId();

            var result = await _courseService.GetCreatedCoursesAsync(targetId, GetCurrentUserId(), searchTerm, sportTypeId, page, size);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCourseDetails(Guid id)
        {
            var course = await _courseService.GetCourseDetailsAsync(id, GetCurrentUserId());
            return course != null ? Ok(course) : NotFound(AuthResponseDto.Failure("Course not found."));
        }

        [HttpGet("{id}/lessons")]
        public async Task<IActionResult> GetCourseLessons(Guid id)
        {
            var lessons = await _courseService.GetCourseLessonsAsync(id, GetCurrentUserId());
            return Ok(lessons);
        }

        /// <summary>
        /// Only the owner/creator should see who is enrolled
        /// </summary>
        [Authorize(Roles = CreatorRoles)]
        [HttpGet("{id}/enrolled-users")]
        public async Task<IActionResult> GetEnrolledUsers(Guid id)
        {
            var users = await _courseService.GetEnrolledUsersAsync(id);
            return Ok(users);
        }

        #endregion

        #region Progress & Revenue (Personal/Creator Data)

        [HttpPost("lessons/{lessonId}/progress")]
        public async Task<IActionResult> UpdateProgress(Guid lessonId, [FromBody] ProgressUpdateDto dto)
        {
            var result = await _courseService.UpdateUserProgressAsync(
                lessonId, dto.WatchedTime, dto.IsWatched, dto.ZoomScale, GetCurrentUserId());
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Financial data is strictly for creators
        /// </summary>
        /// 
        //[Authorize(Roles = CreatorRoles)]
        //[HttpGet("revenue-report")]
        //public async Task<IActionResult> GetRevenueReport([FromQuery] int month, [FromQuery] int year)
        //{
        //    var report = await _courseService.GetRevenueReportAsync(month, year, GetCurrentUserId());
        //    return Ok(report);
        //}

        [Authorize(Roles = CreatorRoles)]
        [HttpGet("{courseId}/revenue-report")]
        public async Task<IActionResult> GetCourseRevenue(Guid courseId, [FromQuery] int month, [FromQuery] int year)
        {
            var report = await _courseService.GetCourseRevenueReportAsync(courseId, month, year, GetCurrentUserId());
            return Ok(report);
        }
        #endregion

        #region Enrollment Logic

        [HttpPost("{id}/enroll")]
        public async Task<IActionResult> Enroll(Guid id)
        {
            var result = await _courseService.EnrollInCourseAsync(id, GetCurrentUserId());
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPost("{id}/unenroll")]
        public async Task<IActionResult> Unenroll(Guid id)
        {
            var result = await _courseService.UnenrollFromCourseAsync(id, GetCurrentUserId());
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        #endregion
    }
}