using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.DTOs.OpportunityDtos
{
    public class OpportunityDetailsFormDto
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "Title must be between 5 and 100 characters")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Description is required")]
        [MinLength(20, ErrorMessage = "Description should be at least 20 characters long")]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = "Requirements are required")]
        public string Requirements { get; set; } = null!;

        [Required(ErrorMessage = "End Date is required")]
        [DataType(DataType.DateTime)]
        public DateTime EndDate { get; set; }

        [Required(ErrorMessage = "Sport Type is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Sport Type")]
        public int SportTypeId { get; set; }

       
        public IFormFile? MediaFile { get; set; }
        [Url(ErrorMessage = "Please enter a valid URL for the media")]
        public string? uploadedMediaUrl {  get; set; }
    }
}
