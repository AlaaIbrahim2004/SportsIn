using SportsInBLL.DTOs.AdvancedSearch_DTOs;
using SportsInBLL.DTOs.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.Interfaces
{
    public interface ISearchService
    {
        Task<PagedResultDto<SearchResultDto>> ExploreUsersAsync(SearchFilterDto filter, int pageNumber = 1, int pageSize = 10);
    }

}
