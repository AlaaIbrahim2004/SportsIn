using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.DTOs.AdminDashBoard
{
    public class MonthlyRegistrationDto
    {
        public string Month { get; set; } = null!;
        public int UserCount { get; set; }
    }
}
