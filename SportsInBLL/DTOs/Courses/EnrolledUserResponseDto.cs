using SportsInBLL.DTOs.Shared;

namespace SportsInBLL.DTOs.Courses
{
    public class EnrolledUserResponseDto : UserSummaryDto
    {
        public DateTime EnrolledAt { get; set; }
        public double Progress { get; set; }
    }
}
