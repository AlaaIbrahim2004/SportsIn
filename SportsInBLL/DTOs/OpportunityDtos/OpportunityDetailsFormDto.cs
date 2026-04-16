using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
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
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Title must be between 2 and 100 characters")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Description is required")]
        [MinLength(10, ErrorMessage = "Description should be at least 10 characters long")]
        public string Description { get; set; } = null!;

        //[Required(ErrorMessage = "Requirements are required")]
        public string ? AdditionalNotes { get; set; }

        [Required(ErrorMessage = "End Date is required")]
        [DataType(DataType.DateTime)]
        public DateTime EndDate { get; set; }

        [Required(ErrorMessage = "Sport Type is required")]
        [Range(1,5, ErrorMessage = "Please select a valid Sport Type From 1 to 5")]
        public int SportTypeId { get; set; }

       
        public IFormFile? MediaFile { get; set; }
        [Url(ErrorMessage = "Please enter a valid URL for the media")]
        public string? uploadedMediaUrl {  get; set; }

        public OpportunityMatchCriteriaDto MatchCriteria { get; set; } = new OpportunityMatchCriteriaDto();
        [BindNever]
        public bool isAlreadyApplied { get; set; }
    }
}
