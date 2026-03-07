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
        public async Task<string> AskQuestionAsync(string userId, string sessionId, string question)
        {
            // ==========================================
            // 1. التعامل مع الـ Session (الجلسة)
            // ==========================================
            if (string.IsNullOrEmpty(sessionId))
            {
                // لو مفيش Session، نكريت واحدة جديدة
                sessionId = Guid.NewGuid().ToString();
                var newSession = new ChatSession
                {
                    SessionId = sessionId,
                    UserId = userId, // ربطنا المحادثة باليوزر
                    CreatedAt = DateTime.UtcNow
                };
                _context.ChatSessions.Add(newSession);
                await _context.SaveChangesAsync();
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
            await _context.SaveChangesAsync();

            // ==========================================
            // 3. إرسال السؤال للـ Python AI
            // ==========================================
            // بنجهز الداتا اللي هتتبعت للـ Python بنفس شكل الـ JSON اللي هو متوقعه
            var requestPayload = new
            {
                question = question,
                session_id = sessionId
            };

            var httpContent = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(requestPayload),
                System.Text.Encoding.UTF8,
                "application/json");

            // هنا بتكتبي اللينك بتاع الـ Python API بتاعك (سواء Localhost أو اللينك المرفوع)
            // مثلاً: "http://localhost:7860/ask" أو اللينك بتاع HuggingFace
            var response = await _httpClient.PostAsync("https://alaamelek2004-sportsin-ai-backend.hf.space/api/chat", httpContent);

            response.EnsureSuccessStatusCode(); // عشان لو حصل إيرور يضرب Exception ونعرف

            var responseString = await response.Content.ReadAsStringAsync();

            // بنفك الـ JSON اللي راجع من الـ Python عشان نطلع منه الـ "answer" بس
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

            // نرجع الرد للكنترولر (ونرجع معاه الـ SessionId الجديد لو لسه متكريت عشان الفرونت إند يحفظه)
            return aiResponseText;
        }
    }
}
