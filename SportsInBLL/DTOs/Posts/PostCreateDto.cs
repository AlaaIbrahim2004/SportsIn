using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using SportsInDAL.Data.Entities.Enums;

namespace SportsInBLL.DTOs.Posts
{
    public class PostCreateDto
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
        public string? Title { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(300, ErrorMessage = "Description cannot exceed 100 characters.")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "MediaFile is required.")]
        public IFormFile? MediaFile { get; set; }

        [Required(ErrorMessage = "SportType is required.")]
        public SportType SportType { get; set; }
    }
}
