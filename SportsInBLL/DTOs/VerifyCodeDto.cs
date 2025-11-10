using System.ComponentModel.DataAnnotations;

namespace SportsInBLL.DTOs
{
    public class VerifyCodeDto
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Verification Code is required.")]
        public string Code { get; set; } = null!;
    }
}
