namespace SportsInDAL.Data.Entities.Courses
{
    public class Course : BaseEntity
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public string? ThumbnailUrl { get; set; }
        public int SportTypeId { get; set; }


        // Relations
        public virtual ICollection<Lesson> Lessons { get; set; } = new HashSet<Lesson>();
        public virtual ICollection<Enrollment> Enrollments { get; set; } = new HashSet<Enrollment>();
        public virtual SportTypeEntity SportType { get; set; } = null!;
        #region Recommendation
        public string? GorseLabels { get; set; }
        #endregion
    }
}
