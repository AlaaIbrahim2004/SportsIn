namespace SportsInBLL.DTOs.Posts
{
    public class PostCommentResponseDto
    {
        public int CommentId { get; set; }
        public string? Name { get; set; }
        public string? Picture { get; set; }
        public string? Text { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
