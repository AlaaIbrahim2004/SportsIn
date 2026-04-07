using SportsInBLL.DTOs.AdminDashBoard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.Interfaces.AdminDashBoard
{
    public interface IAdminService
    
    {
        Task<DashboardKpiDto> GetDashboardStatsAsync();

    }
}
