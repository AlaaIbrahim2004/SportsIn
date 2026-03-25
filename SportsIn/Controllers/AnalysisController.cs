using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsInBLL.DTOs.Video_Analysis;
using SportsInBLL.Interfaces;
using System.Security.Claims;

namespace SportsInPL.Controllers
{
    [Authorize]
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
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized("User is not logged in properly.");
                }

                var result = await _analysisService.AnalyzeAndSaveAsync(request.video_url, request.keeper_height_m, userId);
                return Ok(result); // هيرجع الداتا اللي اتسجلت في الداتابيز للـ Frontend
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("analyze-player")]
        public async Task<IActionResult> AnalyzePlayer([FromBody] PlayerApiRequestDto request)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized("User is not logged in properly.");
                }

                var result = await _analysisService.AnalyzePlayerAndSaveAsync(request.video_url, userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("analyze-dribbling")]
        public async Task<IActionResult> AnalyzeDribbling([FromBody] PlayerApiRequestDto request)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized("User is not logged in properly.");
                }

                var result = await _analysisService.AnalyzeDribblingAndSaveAsync(request.video_url, userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
