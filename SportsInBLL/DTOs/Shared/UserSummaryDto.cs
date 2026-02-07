namespace SportsInBLL.DTOs.Shared
{
    public class UserSummaryDto
    {
        public string UserId { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string? ProfilePictureUrl { get; set; }
    }
}
