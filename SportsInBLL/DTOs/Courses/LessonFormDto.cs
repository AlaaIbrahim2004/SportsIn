using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace SportsInBLL.DTOs.Courses
{
    public class LessonFormDto
    {
        [Required(ErrorMessage = "Lesson title is required.")]
        [StringLength(200)]
        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        public IFormFile? VideoFile { get; set; }

        public double Duration { get; set; }

        [Range(0, int.MaxValue)]
        public int Order { get; set; } // Sequence of the lesson in the course
    }
}
