using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.DTOs.AdminDashBoard
{
    /// <summary>
    /// Filter parameters for the Admin Users Grid
    /// </summary>
    public class AdminUserFilterDto
    {
        public string? SearchTerm { get; set; }
        public string? UserType { get; set; } // "Player", "Club", etc.
        public bool? IsVerifiedOnly { get; set; }
        public bool? IsBannedOnly { get; set; }
    }
}
