using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SportsInBLL.Interfaces;

namespace SportsInPL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LookupsController : ControllerBase
    {
        private readonly ILookupService _lookupService;

        public LookupsController(ILookupService lookupService)
        {
            _lookupService = lookupService;
        }
        [HttpGet("certifications")]
        public async Task<IActionResult> GetCertifications()
        {

            var result = await _lookupService.GetCertificationsAsync();
            return Ok(result);
        }
    }
}
