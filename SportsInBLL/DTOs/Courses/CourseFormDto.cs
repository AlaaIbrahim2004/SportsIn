using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace SportsInBLL.DTOs.Courses
{
    public class CourseFormDto
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(1500, ErrorMessage = "Description cannot exceed 1500 characters.")]
        public string Description { get; set; } = null!;

        [Range(0, double.MaxValue, ErrorMessage = "Price must be a positive value.")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Sport Type is required.")]
        public int SportTypeId { get; set; }

        public IFormFile? ThumbnailFile { get; set; } // Cover Image
    }
}
