namespace SportsInBLL.DTOs.Courses
{
    public class LessonResponseDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string VideoUrl { get; set; } = null!;

        // Duration of the video in seconds
        public double Duration { get; set; }

        // The sequence of the lesson within the course
        public int Order { get; set; }

        // --- User Specific Progress (Contextual) ---
        // These fields are populated based on UserLessonProgress

        public bool IsWatched { get; set; } // Whether the current user finished this lesson
        public double WatchedTime { get; set; } // Last timestamp (seconds) saved for the user
        public double VideoZoomScale { get; set; } // User's preferred zoom level
    }
}
