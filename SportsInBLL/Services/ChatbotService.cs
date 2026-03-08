using Microsoft.EntityFrameworkCore;
using SportsInBLL.DTOs.Chatbot;
using SportsInBLL.Interfaces;
using SportsInDAL.Data.DBContexts;
using SportsInDAL.Data.Entities.chatbot;

namespace SportsInBLL.Services
{
    public class ChatbotService : IChatbotService
    {
        private readonly HttpClient _httpClient;
        private readonly ApplicationDBContext _context;
        private readonly string _aiServiceUrl = "https://alaamelek2004-sportsin-ai-backend.hf.space/api/chat";

        public ChatbotService(ApplicationDBContext context, HttpClient httpClient)
        {
            _context = context;
            _httpClient = httpClient;
        }

        // ضفنا parameter جديد اسمه userId
        public async Task<AiChatResponse> AskQuestionAsync(string userId, string sessionId, string question)
        {
            // 💡 متغير بره الشروط خالص عشان نحتفظ باسم السيشن ونرجعه في الآخر
            string currentSessionName = "";

            // ==========================================
            // 1. التعامل مع الـ Session (الجلسة) وتسميتها
            // ==========================================
            if (string.IsNullOrEmpty(sessionId))
            {
                // لو مفيش Session، نكريت واحدة جديدة ونسميها بأول سؤال
                sessionId = Guid.NewGuid().ToString();
                currentSessionName = question.Length > 30 ? question.Substring(0, 30) + "..." : question;

                var newSession = new ChatSession
                {
                    SessionId = sessionId,
                    UserId = userId,
                    SessionName = currentSessionName,
                    CreatedAt = DateTime.UtcNow
                };
                _context.ChatSessions.Add(newSession);
            }
            else
            {
                // لو السيشن مبعوتة، نجيبها من الداتابيز
                var session = await _context.ChatSessions
                    .FirstOrDefaultAsync(s => s.SessionId == sessionId && s.UserId == userId);

                if (session != null)
                {
                    var messageCount = await _context.ChatMessages.CountAsync(m => m.SessionId == sessionId);

                    // لو دي أول رسالة أو اسمها لسه الافتراضي، نغيره
                    if (messageCount == 0 || session.SessionName == "New Session" || string.IsNullOrEmpty(session.SessionName))
                    {
                        session.SessionName = question.Length > 30 ? question.Substring(0, 30) + "..." : question;
                        _context.ChatSessions.Update(session);
                    }

                    // 💡 نحفظ الاسم في المتغير بتاعنا (سواء اتغير أو فضل زي ما هو)
                    currentSessionName = session.SessionName;
                }
            }

            // ==========================================
            // 2. حفظ سؤال اليوزر في الداتابيز
            // ==========================================
            var userMessage = new ChatMessage
            {
                SessionId = sessionId,
                Sender = "User",
                Content = question,
                SentAt = DateTime.UtcNow
            };
            _context.ChatMessages.Add(userMessage);

            // بنسيف التعديلات مرة واحدة 
            await _context.SaveChangesAsync();

            // ==========================================
            // 3. إرسال السؤال للـ Python AI
            // ==========================================
            var requestPayload = new
            {
                question = question,
                session_id = sessionId
            };

            var httpContent = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(requestPayload),
                System.Text.Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PostAsync("https://alaamelek2004-sportsin-ai-backend.hf.space/api/chat", httpContent);
            response.EnsureSuccessStatusCode();

            var responseString = await response.Content.ReadAsStringAsync();

            using var jsonDoc = System.Text.Json.JsonDocument.Parse(responseString);
            string aiResponseText = jsonDoc.RootElement.GetProperty("answer").GetString();

            // ==========================================
            // 4. حفظ رد الـ AI في الداتابيز
            // ==========================================
            var aiMessage = new ChatMessage
            {
                SessionId = sessionId,
                Sender = "AI",
                Content = aiResponseText,
                SentAt = DateTime.UtcNow
            };
            _context.ChatMessages.Add(aiMessage);
            await _context.SaveChangesAsync();

            // ==========================================
            // 5. إرجاع النتيجة للكنترولر
            // ==========================================
            return new AiChatResponse
            {
                status = "success",
                session_id = sessionId,
                session_name = currentSessionName, // 👈 استخدمنا المتغير هنا بأمان تام
                answer = aiResponseText
            };
        }        // 1. جلب كل المحادثات الخاصة باليوزر
        public async Task<IEnumerable<SessionResponseDto>> GetUserSessionsAsync(string userId)
        {
            return await _context.ChatSessions
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.CreatedAt) // ترتيب من الأحدث للأقدم
                .Select(s => new SessionResponseDto
                {
                    SessionId = s.SessionId,
                    SessionName = s.SessionName, // غيريها حسب اسم البروبيرتي عندك
                    CreatedAt = s.CreatedAt
                }).ToListAsync();
        }

        // 2. جلب رسايل محادثة معينة
        public async Task<IEnumerable<MessageResponseDto>> GetSessionMessagesAsync(string userId, string sessionId)
        {
            // الأول نتأكد إن السيشن دي تخص اليوزر ده عشان السكيورتي
            var sessionExists = await _context.ChatSessions
                .AnyAsync(s => s.SessionId == sessionId && s.UserId == userId);

            if (!sessionExists) return new List<MessageResponseDto>();

            return await _context.ChatMessages
                .Where(m => m.SessionId == sessionId)
                .OrderBy(m => m.SentAt) // ترتيب من الأقدم للأحدث عشان الشات يبان صح
                .Select(m => new MessageResponseDto
                {
                    Role = m.Sender, // user or bot
                    Content = m.Content,
                    Timestamp = m.SentAt
                }).ToListAsync();
        }

        // 3. مسح محادثة
        public async Task<bool> DeleteSessionAsync(string userId, string sessionId)
        {
            var session = await _context.ChatSessions
                .FirstOrDefaultAsync(s => s.SessionId == sessionId && s.UserId == userId);

            if (session == null) return false;

            // لما تمسحي السيشن، المفروض الرسايل بتاعتها تتمسح لو انتي عاملة Cascade Delete في الداتابيز
            _context.ChatSessions.Remove(session);
            await _context.SaveChangesAsync();
            return true;
        }

        // 4. تغيير اسم المحادثة
        public async Task<bool> RenameSessionAsync(string userId, string sessionId, string newName)
        {
            var session = await _context.ChatSessions
                .FirstOrDefaultAsync(s => s.SessionId == sessionId && s.UserId == userId);

            if (session == null) return false;

            session.SessionName = newName; // غيري الاسم حسب الموديل عندك
            _context.ChatSessions.Update(session);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
