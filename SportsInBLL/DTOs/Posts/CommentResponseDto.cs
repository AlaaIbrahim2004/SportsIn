using SportsInBLL.DTOs.Shared;

namespace SportsInBLL.DTOs.Posts
{
    public class CommentResponseDto : UserSummaryDto
    {
        public Guid CommentId { get; set; }
        public string Text { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}
