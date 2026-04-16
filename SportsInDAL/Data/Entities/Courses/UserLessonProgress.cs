namespace SportsInDAL.Data.Entities.Courses
{
    public class UserLessonProgress : BaseEntity
    {
        public Guid LessonId { get; set; }

        public double WatchedTime { get; set; }
        public bool IsWatched { get; set; }
        public DateTime LastWatchedAt { get; set; }
        public double VideoZoomScale { get; set; } = 1.0;


        // Relationships
        public virtual Lesson Lesson { get; set; } = null!;
    }
}
