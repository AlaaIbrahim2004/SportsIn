using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsInBLL.DTOs.AdvancedSearch_DTOs; 
using SportsInBLL.Interfaces;
using System.Threading.Tasks;

namespace SportsInPL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] 
    public class SearchController : ControllerBase
    {
        private readonly ISearchService _searchService;

        public SearchController(ISearchService searchService)
        {
            _searchService = searchService;
        }

        /// <summary>
        /// Explores and searches for users (Athletes, Coaches, Clubs, etc.) using dynamic filters.
        /// Supports pagination for high performance.
        /// </summary>
        [HttpGet("explore")]
        public async Task<IActionResult> ExploreUsers(
            [FromQuery] SearchFilterDto filter,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await _searchService.ExploreUsersAsync(filter, pageNumber, pageSize);
            return Ok(result);
        }
    }
}