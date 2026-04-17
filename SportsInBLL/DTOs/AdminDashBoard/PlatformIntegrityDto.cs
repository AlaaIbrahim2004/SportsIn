using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.DTOs.AdminDashBoard
{
    public class PlatformIntegrityDto
    {
        public int VerifiedUsers { get; set; }
        public int NormalActiveUsers { get; set; }
        public int BannedUsers { get; set; }
    }
}
