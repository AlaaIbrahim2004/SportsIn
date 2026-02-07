using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.DTOs.Profile_DTOs
{
    public class ConnectionResponseDto
    {
        [Required(ErrorMessage = "Sender ID is required.")]
        public string SenderId { get; set; } = null!;

        [Required(ErrorMessage = "Action status is required.")]
        [RegularExpression("^(Accepted|Rejected)$", ErrorMessage = "Status must be 'Accepted' or 'Rejected'.")]
        public string Status { get; set; } = null!;
    }
}
