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

        [HttpGet("get-sessions")]
        [Authorize]
        public async Task<IActionResult> GetUserSessions()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var sessions = await _aiService.GetUserSessionsAsync(userId);
            return Ok(sessions);
        }

        [HttpGet("get-messages/{sessionId}")]
        [Authorize]
        public async Task<IActionResult> GetSessionMessages(string sessionId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var messages = await _aiService.GetSessionMessagesAsync(userId, sessionId);
            return Ok(messages);
        }

        [HttpDelete("delete-session/{sessionId}")]
        [Authorize]
        public async Task<IActionResult> DeleteSession(string sessionId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isDeleted = await _aiService.DeleteSessionAsync(userId, sessionId);

            if (isDeleted) return Ok(new { Message = "تم مسح المحادثة بنجاح" });
            return BadRequest("حدث خطأ، قد تكون المحادثة غير موجودة أو لا تملك صلاحية مسحها.");
        }

        [HttpPut("rename-session/{sessionId}")]
        [Authorize]
        public async Task<IActionResult> RenameSession(string sessionId, [FromBody] RenameSessionDto request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isRenamed = await _aiService.RenameSessionAsync(userId, sessionId, request.NewName);

            if (isRenamed) return Ok(new { Message = "تم تغيير اسم المحادثة بنجاح" });
            return BadRequest("حدث خطأ أثناء تغيير الاسم.");
        }
    }
}
