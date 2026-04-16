using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.DTOs.Profile_DTOs
{
    public class ConnectionRequestDto
    {
        [Required(ErrorMessage = "Target User ID is required.")]
        public string ReceiverId { get; set; } = null!;
    }
}
