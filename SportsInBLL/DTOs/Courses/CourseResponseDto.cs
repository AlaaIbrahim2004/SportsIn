using SportsInBLL.DTOs.Shared;

namespace SportsInBLL.DTOs.Courses
{
    public class CourseResponseDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public string? ThumbnailUrl { get; set; }
        public int SportTypeId { get; set; }
        public DateTime CreatedAt { get; set; }

        public UserSummaryDto Owner { get; set; } = null!; // UserSummaryDto used in Achievements

        // Contextual Fields (Calculated in Service)
        public bool IsEnrolled { get; set; }
        public bool IsOwner { get; set; }
        public double Progress { get; set; } // Percentage 0-100

        // Statistics
        public int LessonsCount { get; set; }
        public double TotalDurationHours { get; set; }
        public int EnrolledUsersCount { get; set; }
    }
}
