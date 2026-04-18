using SportsInBLL.DTOs.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.Interfaces
{
    public interface ILookupService
    {
       // Task<IEnumerable<LookupItemDto>> GetSportsAsync();
        Task<IEnumerable<LookupItemDto>> GetCertificationsAsync();
    }
}
