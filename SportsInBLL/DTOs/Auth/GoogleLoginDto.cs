using System.ComponentModel.DataAnnotations;

namespace SportsInBLL.DTOs
{
    public class GoogleLoginDto
    {
        [Required(ErrorMessage = "IdToken is required.")]
        public string IdToken { get; set; } = null!;
    }
}
