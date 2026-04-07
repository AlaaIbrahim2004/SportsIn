using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.DTOs.AdvancedSearch_DTOs
{
    public class SearchResultDto
    {
        public string UserId { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string? ProfilePictureUrl { get; set; }
        public string UserType { get; set; } = null!;
        public string? Location { get; set; }
        public string? Position { get; set; }
    }

}
