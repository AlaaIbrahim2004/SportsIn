using System.ComponentModel.DataAnnotations;

namespace SportsInBLL.DTOs.Posts
{
    public class CommentFormDto
    {
        [Required(ErrorMessage = "Text is required.")]
        [StringLength(100, ErrorMessage = "Text cannot exceed 100 characters.")]
        public string Text { get; set; } = null!;
    }
}
