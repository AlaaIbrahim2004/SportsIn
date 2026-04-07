namespace SportsInDAL.Data.Entities.Achievements
{
    public class Achievement : BaseEntity
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string? MediaUrl { get; set; } // Cloudinary
        public DateTime AchievementDate { get; set; }
    }
}
