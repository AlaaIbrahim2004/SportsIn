using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.DTOs.AdvancedSearch_DTOs
{
    public class SearchFilterDto
    {
        public string? Query { get; set; } // Search by First or Last Name
        public string? Location { get; set; } // Filter by City/Region (Exists in AppUser)
        public int? MinAge { get; set; }
        public int? MaxAge { get; set; }
        public string? Position { get; set; } // Field position (e.g., Striker, Defender)
        public int? SportTypeId { get; set; } // Enum integer value for Sport
        public string? UserType { get; set; } // "Athlete", "Coach", "Club", "Scout", "Institute"
    }

}
