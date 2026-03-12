using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using SportsInDAL.Data.Entities.Enums.Advertisements;

namespace SportsInBLL.DTOs.Advertisements
{
    public class AdFormDto
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
        public string Title { get; set; } = null!;
        [Required(ErrorMessage = "Description is required.")]
        [StringLength(700, ErrorMessage = "Description cannot exceed 700 characters.")]
        public string Description { get; set; } = null!;
        public IFormFile? MediaFile { get; set; }
        public decimal Price { get; set; }
        public string? ActionUrl { get; set; }
        public string? ActionText { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int SportTypeId { get; set; }
        public double VideoDuration { get; set; }
        public List<AudienceType> TargetAudiences { get; set; } = new();
    }
}
