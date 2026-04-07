using SportsInBLL.DTOs.Shared; // المجلد الموحد للـ DTOs العامة

namespace SportsInBLL.DTOs.Posts
{
    public class PostResponseDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public bool IsActive { get; set; }
        public string? MediaUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public int SportTypeId { get; set; }


        public double VideoDuration { get; set; }
        public double WatchedTime { get; set; }
        public bool IsWatched { get; set; }
        public DateTime? LastWatchedAt { get; set; }
        public double VideoZoomScale { get; set; }


        public UserSummaryDto Author { get; set; } = null!;
        public int LikesCount { get; set; }
        public int CommentsCount { get; set; }
        public bool IsLikedByCurrentUser { get; set; }


        public List<LikerResponseDto> TopLikers { get; set; } = new();
        public List<CommentResponseDto> TopComments { get; set; } = new();
    }
}