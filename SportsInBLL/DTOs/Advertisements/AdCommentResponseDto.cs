using SportsInBLL.DTOs.Shared;

namespace SportsInBLL.DTOs.Advertisements
{
    public class AdCommentResponseDto : UserSummaryDto
    {
        public Guid CommentId { get; set; }
        public string Text { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}
