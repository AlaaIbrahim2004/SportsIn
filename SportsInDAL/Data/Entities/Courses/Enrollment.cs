namespace SportsInDAL.Data.Entities.Courses
{
    public class Enrollment : BaseEntity
    {
        // Course
        public Guid CourseId { get; set; }
        public virtual Course Course { get; set; } = null!;

        // Price and date
        public decimal PricePaid { get; set; }

        // Statue of course
        public bool IsCompleted { get; set; }

    }
}
