using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace SportsInBLL.DTOs.Posts
{
    public class PostDetailsFormDto
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string Description { get; set; } = null!;

        public IFormFile? MediaFile { get; set; }

        [Required(ErrorMessage = "Sport Type is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Sport Type.")]
        public int SportTypeId { get; set; }
    }
}
