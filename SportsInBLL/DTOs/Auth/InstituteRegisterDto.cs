using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.DTOs
{
    public class InstituteRegisterDto : BaseRegisterDto
    {
        [Required(ErrorMessage = "Institute name is required.")]
        [StringLength(100, ErrorMessage = "Institute name cannot exceed 100 characters.")]
        public string InstituteName { get; set; } = null!;

        // Email, Password, ConfirmPassword, Location جايين من الأب

        [Required(ErrorMessage = "Industry is required.")]
        [StringLength(100, ErrorMessage = "Industry cannot exceed 100 characters.")]
        public string Industry { get; set; } = null!;

    }
}
