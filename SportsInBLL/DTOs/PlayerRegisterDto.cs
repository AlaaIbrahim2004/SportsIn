using SportsInDAL.Data.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.DTOs
{
    public class PlayerRegisterDto : BaseRegisterDto
    {
        [Required(ErrorMessage = "First name is required.")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters.")]
        public string FirstName { get; set; } = null!;

        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters.")]
        public string LastName { get; set; } = null!;

        [Required(ErrorMessage = "Height is required.")]
        [Range(100.0, 250.0, ErrorMessage = "Height must be between 100 and 250 cm.")]
        public double Height { get; set; }

        [Required(ErrorMessage = "Weight is required.")]
        [Range(30.0, 200.0, ErrorMessage = "Weight must be between 30 and 200 kg.")]
        public double Weight { get; set; }

        [Required(ErrorMessage = "Sport name is required.")]
        public SportType SportName { get; set; }  // (ده هيتحول لـ enum SportType في الـ Service)

        [Required(ErrorMessage = "Age is required.")]
        [Range(5, 99, ErrorMessage = "Age must be between 5 and 99.")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        // Validation للـ enum بيحصل أوتوماتيك (لو بعت قيمة مش موجودة هيرجع error)
        public Gender Gender { get; set; }

        [StringLength(100, ErrorMessage = "Club name cannot exceed 100 characters.")]
        public string? Club { get; set; } // (Nullable - اختياري)

        [StringLength(50, ErrorMessage = "Position cannot exceed 50 characters.")]
        public string? Position { get; set; } // (Nullable - اختياري)
    }

}

