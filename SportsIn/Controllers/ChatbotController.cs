using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsInBLL.DTOs.Chatbot;
using SportsInBLL.Interfaces;
using System.Security.Claims;

namespace SportsInPL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatbotController : ControllerBase
    {
        private readonly IChatbotService _aiService;

        public ChatbotController(IChatbotService aiService)
        {
            _aiService = aiService;
        }

        [HttpPost("ask")]
        [Authorize] // لازم اليوزر يكون عامل Login عشان نعرف هو مين
        public async Task<IActionResult> Ask([FromBody] AiChatRequest request)
        {
            // 1. بنجيب الـ ID بتاع اليوزر من الـ Token
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("يجب تسجيل الدخول أولاً");
            }

            // 2. بننده السيرفيس وبنبعت الـ 3 حاجات بالترتيب!
            var result = await _aiService.AskQuestionAsync(userId, request.session_id, request.question);

            return Ok(new { Answer = result });
        }
    }
}
