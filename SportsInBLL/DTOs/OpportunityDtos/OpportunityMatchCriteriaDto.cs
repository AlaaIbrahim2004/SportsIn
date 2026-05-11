using SportsInDAL.Data.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.DTOs.OpportunityDtos
{
    public class OpportunityMatchCriteriaDto
    {
        [StringLength(20)]
        public string? TargetUserType { get; set; }
        public Gender? TargetGender { get; set; }
        [Range(5, 60, ErrorMessage = "Max Age must be between 5 and 60")]
        public int? MinAge { get; set; }
        [Range(5, 60, ErrorMessage = "Max Age must be between 5 and 60")]
        public int? MaxAge { get; set; }
        [StringLength(100)]
        public string? TargetLocation { get; set; }
        [StringLength(50)]
        public string? TargetPosition { get; set; }
        [Range(100.0, 250.0, ErrorMessage = "Height must be realistic (in cm)")]
        public double? MinHeight { get; set; }
        [Range(100.0, 250.0, ErrorMessage = "Height must be realistic (in cm)")]
        public double? MaxHeight { get; set; }
        [Range(30.0, 200.0, ErrorMessage = "Weight must be realistic (in kg)")]
        public double? MinWeight { get; set; }
        [Range(30.0, 2000.0, ErrorMessage = "Weight must be realistic (in kg)")]
        public double? MaxWeight { get; set; }
        [StringLength(100)]
        public string? PreferredClubExperience { get; set; }
        [StringLength(100)]
        public string? TargetSpecialization { get; set; }
        public int? MinExperienceYears { get; set; }
        public string? RequiredCertifications { get; set; }
        public Gender Gender { get; set; }
    }
}
