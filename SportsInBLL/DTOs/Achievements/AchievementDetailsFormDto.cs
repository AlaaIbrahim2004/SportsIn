using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace SportsInBLL.DTOs.Achievements
{
    public class AchievementDetailsFormDto
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(700, ErrorMessage = "Description cannot exceed 700 characters.")]
        public string Description { get; set; } = null!;
        public DateTime AchievementDate { get; set; }
        public IFormFile? MediaFile { get; set; } // Cloudinary
    }
}

