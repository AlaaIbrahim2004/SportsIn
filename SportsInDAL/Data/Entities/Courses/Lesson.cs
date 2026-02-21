namespace SportsInDAL.Data.Entities.Courses
{
    public class Lesson : BaseEntity
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string VideoUrl { get; set; } = null!;
        public double Duration { get; set; }
        public int Order { get; set; }


        public Guid CourseId { get; set; }
        public virtual Course Course { get; set; } = null!;
        public virtual ICollection<UserLessonProgress> UserProgresses { get; set; } = new HashSet<UserLessonProgress>();
    }
}
