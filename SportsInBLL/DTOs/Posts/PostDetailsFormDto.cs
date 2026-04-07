using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace SportsInBLL.DTOs.Posts
{
    public class PostDetailsFormDto
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(700, ErrorMessage = "Description cannot exceed 700 characters.")]
        public string Description { get; set; } = null!;

        public IFormFile? MediaFile { get; set; }
        public double VideoDuration { get; set; }

        [Required(ErrorMessage = "Sport Type is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Sport Type.")]
        public int SportTypeId { get; set; }
    }
}
