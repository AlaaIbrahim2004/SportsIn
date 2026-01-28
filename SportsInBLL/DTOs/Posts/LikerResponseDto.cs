namespace SportsInBLL.DTOs.Posts
{
    public class LikerResponseDto
    {
        public string? UserId { get; set; }
        public string? Name { get; set; }
        public string? ProfilePicture { get; set; }
        public DateTime LikedAt { get; set; }
    }
}
