using SportsInBLL.DTOs.Shared;

namespace SportsInBLL.DTOs.Achievements
{
    public class AchievementResponseDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string? MediaUrl { get; set; }
        public DateTime AchievementDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public UserSummaryDto Owner { get; set; } = null!;
    }
}