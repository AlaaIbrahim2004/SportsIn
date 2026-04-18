using SportsInDAL.Data.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.DTOs
{
   public class CoachRegisterDto:BaseRegisterDto
    {
        [Required(ErrorMessage = "First name is required.")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters.")]
        public string FirstName { get; set; } = null!;

        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters.")]
        public string LastName { get; set; } = null!;

        [Required(ErrorMessage = "Years of experience is required.")]
        [Range(0, 60, ErrorMessage = "Years of experience must be between 0 and 60.")]
        public int YearsOfExperience { get; set; }

        [Required(ErrorMessage = "Sport name is required.")]
        public SportType SportName { get; set; }

        // --- الإضافات الجديدة للمدرب بناءً على طلبك ---
        [Required(ErrorMessage = "Gender is required.")]
        public Gender Gender { get; set; }
        public bool Club { get; set; } // (Nullable)

        public string Specialist { get; set; } = null!; // 
        public List<int>? CertificationsIds { get; set; } // 
        public string? CurrentClubName { get; set; } 
    }
}
