using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsInBLL.DTOs.Video_Analysis;
using SportsInBLL.Interfaces;

/*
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


        [HttpPost("analyze-match")]
        public async Task<IActionResult> AnalyzeMatch([FromBody] MatchApiRequestDto request)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized("User is not logged in properly.");
                }

                var result = await _analysisService.AnalyzeMatchAndSaveAsync(request.video_url, userId);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

    }
}
*/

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

        // --- (Analyze Operations) ---

        [HttpPost("analyze-drill")]
        public async Task<IActionResult> AnalyzeDrill([FromBody] AiApiRequestDto request, [FromQuery] string targetUserId)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized("User is not logged in properly.");
                }
                var result = await _analysisService.AnalyzeAndSaveAsync(request.video_url, request.keeper_height_m, userId!, targetUserId);
                return Ok(result);
            }
            catch (Exception ex) { return StatusCode(500, ex.Message); }
        }

        [HttpPost("analyze-player")]
        public async Task<IActionResult> AnalyzePlayer([FromBody] PlayerApiRequestDto request, [FromQuery] string targetUserId)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized("User is not logged in properly.");
                }
                var result = await _analysisService.AnalyzePlayerAndSaveAsync(request.video_url, userId!, targetUserId);
                return Ok(result);
            }
            catch (Exception ex) { return StatusCode(500, ex.Message); }
        }

        [HttpPost("analyze-dribbling")]
        public async Task<IActionResult> AnalyzeDribbling([FromBody] PlayerApiRequestDto request, [FromQuery] string targetUserId)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized("User is not logged in properly.");
                }
                var result = await _analysisService.AnalyzeDribblingAndSaveAsync(request.video_url, userId!, targetUserId);
                return Ok(result);
            }
            catch (Exception ex) { return StatusCode(500, ex.Message); }
        }

        [HttpPost("analyze-match")]
        public async Task<IActionResult> AnalyzeMatch([FromBody] MatchApiRequestDto request, [FromQuery] string targetUserId)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized("User is not logged in properly.");
                }
                var result = await _analysisService.AnalyzeMatchAndSaveAsync(request.video_url, userId!, targetUserId);
                return Ok(result);
            }
            catch (Exception ex) { return StatusCode(500, ex.Message); }
        }

        // --- (Search & Queries) ---

        [HttpGet("my-analyzed-users")]
        public async Task<IActionResult> GetMyAnalyzedUsers([FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User is not logged in properly.");
            }
            var result = await _analysisService.GetMyAnalyzedUsersPagedAsync(userId!, page, size);
            return Ok(result);
        }

        [HttpGet("target-analyses/{targetUserId}")]
        public async Task<IActionResult> GetAnalysesForTarget(string targetUserId, [FromQuery] bool? isPaid, [FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User is not logged in properly.");
            }
            var result = await _analysisService.GetAnalysesForTargetPagedAsync(userId!, targetUserId, isPaid, page, size);
            return Ok(result);
        }

        [HttpGet("my-self-analyses")]
        public async Task<IActionResult> GetSelfAnalyses([FromQuery] string? userId, [FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            var targetUserId = userId ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(targetUserId))
            {
                return Unauthorized("User ID is required or user is not logged in properly.");
            }
            var result = await _analysisService.GetSelfAnalysesPagedAsync(targetUserId, page, size);
            return Ok(result);
        }

        [HttpGet("search/library")]
        public async Task<IActionResult> SearchMyLibrary([FromQuery] string? term, [FromQuery] string? type, [FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User is not logged in properly.");
            }
            var result = await _analysisService.GetMyLibrarySearchPagedAsync(userId!, term, type, page, size);
            return Ok(result);
        }

        [HttpGet("search/public")]
        [AllowAnonymous]
        public async Task<IActionResult> SearchPublicTalents([FromQuery] string? term, [FromQuery] string? type, [FromQuery] int page = 1, [FromQuery] int size = 10)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User is not logged in properly.");
            }
            var result = await _analysisService.GetPublicTalentsSearchPagedAsync(userId, term, type, page, size);
            return Ok(result);
        }

        // --- (Details, Execution & Delete) ---

        [HttpGet("report/{id}")]
        public async Task<IActionResult> GetReport(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User is not logged in properly.");
            }
            var result = await _analysisService.GetAnalysisDetailsAsync(id, userId!);
            return result == null ? NotFound("Report not found.") : Ok(result);
        }

        [HttpPost("execute-paid-analysis/{gatewayTransactionId}")]
        public async Task<IActionResult> ExecutePaidAnalysis(string gatewayTransactionId)
        {
            try
            {
                var result = await _analysisService.ExecuteAnalysisByTransactionAsync(gatewayTransactionId);
                return Ok(result);
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAnalysis(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User is not logged in properly.");
            }
            var result = await _analysisService.DeleteAnalysisAsync(id, userId!);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }
    }
}