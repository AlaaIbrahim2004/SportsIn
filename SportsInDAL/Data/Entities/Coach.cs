using SportsInDAL.Data.Entities.Enums;

namespace SportsInDAL.Data.Entities
{
    public class Coach:AppUser
    {
        // 1-to-1 relationship with ApplicationUser
        // public string ApplicationUserId { get; set; }
        //public ApplicationUser User { get; set; }
        public string? Club { get; set; }
        public string Specialist { get; set; } = null!;
        public int Experience_Years { get; set; }
        public List<string>? Certifications { get; set; }
        public SportType SportType { get; set; }

        // 1-to-Many: A Coach can create many Courses
        //  public ICollection<Course> Courses { get; set; } = new List<Course>();

        // 1-to-Many: A Coach can perform many Analyses
        // public ICollection<PerformanceAnalysis> Analyses { get; set; } = new List<PerformanceAnalysis>();
    }
}
