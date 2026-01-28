using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.DTOs
{
    public class ClubRegisterDto : BaseRegisterDto
    {
        [Required(ErrorMessage = "Club name is required.")]
        [StringLength(100, ErrorMessage = "Club name cannot exceed 100 characters.")]
        public string ClubName { get; set; } = null!;

        // Email, Password, ConfirmPassword, Location جايين من الأب

        [Required(ErrorMessage = "Foundation date is required.")]
        public DateTime FoundationDate { get; set; }

        [Required(ErrorMessage = "At least one sport type ID is required.")]
        [MinLength(1, ErrorMessage = "At least one sport type ID is required.")]
        public List<int> SportTypeIds { get; set; } = new List<int>();

    }
}
