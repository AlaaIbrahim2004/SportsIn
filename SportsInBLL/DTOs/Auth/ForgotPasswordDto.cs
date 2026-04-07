using System.ComponentModel.DataAnnotations;

namespace SportsInBLL.DTOs
{
    public class ForgotPasswordDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;
    }
}
