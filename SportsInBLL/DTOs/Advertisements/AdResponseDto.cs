using SportsInBLL.DTOs.Shared;
using SportsInDAL.Data.Entities.Enums.Advertisements;

namespace SportsInBLL.DTOs.Advertisements
{
    public class AdResponseDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string? MediaUrl { get; set; }
        public decimal Price { get; set; }
        public string? ActionUrl { get; set; }
        public string? ActionText { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int SportTypeId { get; set; }
        public string SportTypeName { get; set; } = null!;
        public double VideoDuration { get; set; }
        public List<AudienceType> TargetAudiences { get; set; } = new();
        public bool IsActive { get; set; }
        public bool IsPaid { get; set; }

        //Watching
        public double WatchedTime { get; set; }
        public bool IsWatched { get; set; }
        public double VideoZoomScale { get; set; }
        public DateTime? LastWatchedAt { get; set; }

        //Statistics
        public int ViewCount { get; set; }
        public int ClickCount { get; set; }
        public int LikesCount { get; set; }
        public int CommentsCount { get; set; }
        public bool IsLikedByCurrentUser { get; set; }

        //User
        public UserSummaryDto Author { get; set; } = null!;
    }
}
