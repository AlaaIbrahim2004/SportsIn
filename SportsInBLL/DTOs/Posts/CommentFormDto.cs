using System.ComponentModel.DataAnnotations;

namespace SportsInBLL.DTOs.Posts
{
    public class CommentFormDto
    {
        [Required(ErrorMessage = "Text is required.")]
        [StringLength(200, ErrorMessage = "Text cannot exceed 200 characters.")]
        public string Text { get; set; } = null!;
    }
}
