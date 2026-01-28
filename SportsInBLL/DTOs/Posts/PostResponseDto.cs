namespace SportsInBLL.DTOs.Posts
{
    public class PostResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string? MediaUrl { get; set; } // link from Cloudinary
        public DateTime CreatedAt { get; set; }

        // User
        public string AuthorName { get; set; }
        public string? AuthorPicture { get; set; }

        // Statistics
        public int LikesCount { get; set; }
        public int CommentsCount { get; set; }
        public bool IsLikedByCurrentUser { get; set; }

        // 3 top first likes and comments
        public List<UserSummaryDto> TopLikers { get; set; } = new();
        public List<PostCommentResponseDto> TopComments { get; set; } = new();
    }
}
