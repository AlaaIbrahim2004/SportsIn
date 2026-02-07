using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.DTOs.Profile_DTOs
{
    public class FollowRequestDto
    {
        [Required(ErrorMessage = "Target User ID is required.")]
        public string TargetId { get; set; } = null!;
    }
}
