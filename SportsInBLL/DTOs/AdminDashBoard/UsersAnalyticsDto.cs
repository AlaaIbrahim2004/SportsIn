using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.DTOs.AdminDashBoard
{
    public class UsersAnalyticsDto
    {
        public PlatformIntegrityDto IntegrityStats { get; set; } = new PlatformIntegrityDto();
        public List<MonthlyRegistrationDto> RegistrationTrend { get; set; } = new List<MonthlyRegistrationDto>();
    }
}
