using Microsoft.AspNetCore.Mvc;
using SportsInBLL.DTOs.Video_Analysis;
using SportsInBLL.Interfaces;

namespace SportsInPL.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnalysisController : ControllerBase
    {
        private readonly IVideoAnalysisService _analysisService;

        public AnalysisController(IVideoAnalysisService analysisService)
        {
            _analysisService = analysisService;
        }

        [HttpPost("analyze-drill")]
        public async Task<IActionResult> AnalyzeDrill([FromBody] AiApiRequestDto request)
        {
            try
            {
                var result = await _analysisService.AnalyzeAndSaveAsync(request.video_url, request.keeper_height_m);
                return Ok(result); // هيرجع الداتا اللي اتسجلت في الداتابيز للـ Frontend
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
