using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SportsInBLL.Interfaces;
using SportsInDAL.Data.Entities.Enums;
using System.Net.Http.Json;

namespace SportsInBLL.Services
{
    public class RecommendationService : IRecommendationService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<RecommendationService> _logger;

        public RecommendationService(HttpClient httpClient, ILogger<RecommendationService> logger, IConfiguration config)
        {
            _httpClient = httpClient;
            _logger = logger;

            var baseUrl = config["GorseSettings:BaseUrl"];
            var apiKey = config["GorseSettings:ApiKey"];
            // التأكد إن الإعدادات موجودة عشان الكود ميضربش
            if (string.IsNullOrEmpty(baseUrl) || string.IsNullOrEmpty(apiKey))
            {
                _logger.LogWarning("[Gorse] BaseUrl or ApiKey is missing in appsettings.json! Using fallbacks.");
                baseUrl ??= "http://20.216.129.236:8087/";
                apiKey ??= "SportsIn_Secret_Key_2026";
            }

            _httpClient.BaseAddress = new Uri(baseUrl);

            if (!_httpClient.DefaultRequestHeaders.Contains("X-API-Key"))
            {
                _httpClient.DefaultRequestHeaders.Add("X-API-Key", apiKey);
            }
            _httpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
        }

        // ==========================================
        // 1. DATA INJECTION (تغذية جورس بالبيانات)
        // ==========================================

        public async Task SyncUserAsync(string userId, string? gorseLabels)
        {
            try
            {
                // تحويل الـ String لمصفوفة
                var labelsList = string.IsNullOrWhiteSpace(gorseLabels)
                    ? new List<string>()
                    : gorseLabels.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                 .Select(l => l.Trim())
                                 .ToList();

                var body = new
                {
                    UserId = $"user_{userId}",
                    Labels = labelsList
                };

                var response = await _httpClient.PostAsJsonAsync("/api/user", body);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[Gorse] Failed to sync user {userId}");
            }
        }

        public async Task SyncItemAsync(string itemId, List<string> categories, List<string> labels, bool isHidden = false)
        {
            try
            {
                var body = new
                {
                    ItemId = $"{categories[0]}_{itemId}",
                    IsHidden = isHidden,
                    Categories = categories ?? new List<string>(),
                    Labels = labels ?? new List<string>(),
                    Timestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")
                };

                var response = await _httpClient.PostAsJsonAsync("/api/item", body);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[Gorse] Failed to sync item {itemId}");
            }
        }

        public async Task SendFeedbackAsync(string feedbackType, string userId, string itemId, ActivityEntity entityType, ActivityAction actionType)
        {
            try
            {
                var body = new[]
                {
                    new
                    {
                        FeedbackType = feedbackType,
                        UserId = $"user_{userId}",
                        ItemId = (entityType == ActivityEntity.Opportunity)?$"opp_{itemId}": $"{entityType.ToString().ToLower()}_{itemId}",
                        Timestamp = DateTime.UtcNow.ToString("o") // تنسيق الوقت الدولي
                    }
                };

                var response = await _httpClient.PostAsJsonAsync("/api/feedback", body);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[Gorse] Failed to send feedback {feedbackType} for user {userId} on item {itemId}");
            }
        }

        public async Task DeleteFeedbackAsync(string feedbackType, string userId, string itemId, ActivityEntity entityType)
        {
            try
            {
                // بنظبط الـ IDs بنفس الطريقة عشان جورس يفهمنا
                string formattedUserId = $"user_{userId}";
                string formattedItemId = $"{entityType.ToString().ToLower()}_{itemId}";

                // جورس بيستخدم الـ DELETE method للمسار ده
                var response = await _httpClient.DeleteAsync($"/api/feedback/{feedbackType}/{formattedUserId}/{formattedItemId}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[Gorse] Failed to delete feedback {feedbackType} for user {userId} on item {itemId}");
            }
        }
        // ==========================================
        // 2. DATA RETRIEVAL (جلب الترشيحات والداتا)
        // ==========================================

        public async Task<List<string>> GetRecommendationsAsync(string userId, string category, int count = 10, int offset = 0)
        {
            try
            {
                // غيري السطر ده
                var response = await _httpClient.GetAsync($"/api/recommend/user_{userId}?category={category}&n={count}&offset={offset}");
                if (response.IsSuccessStatusCode)
                {
                    var results = await response.Content.ReadFromJsonAsync<List<string>>();
                    return results ?? new List<string>();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[Gorse] Failed to get recommendations for user {userId}");
            }

            return new List<string>();
        }

        public async Task<List<string>> GetLatestAsync(string category, int count = 10)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/latest/{category}?n={count}");

                if (response.IsSuccessStatusCode)
                {
                    var latestItems = await response.Content.ReadFromJsonAsync<List<GorseItemResponse>>();
                    return latestItems?.Select(x => x.ItemId).ToList() ?? new List<string>();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[Gorse] Failed to get latest items.");
            }

            return new List<string>();
        }

        public async Task<List<string>> GetPopularAsync(string category, int count = 10, int offset = 0)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/popular/{category}?n={count}&offset={offset}");
                if (response.IsSuccessStatusCode)
                {
                    var popularItems = await response.Content.ReadFromJsonAsync<List<GorseItemResponse>>();
                    return popularItems?.Select(x => x.ItemId).ToList() ?? new List<string>();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[Gorse] Failed to get popular items.");
            }

            return new List<string>();
        }

        public async Task<List<string>> GetItemNeighborsAsync(string itemId, string category, int count = 100)
        {

            // Gorse naming convention for opportunities
            string formattedId = $"opp_{itemId}";
            string targetUrl = $"/api/item/{formattedId}/neighbors?category={category}&n={count}";

            try
            {
              
              

                // Endpoint: /api/item/{id}/neighbors?category={cat}&n={count}
                var response = await _httpClient.GetAsync(targetUrl);

                if (response.IsSuccessStatusCode)
                {
                    // return await response.Content.ReadFromJsonAsync<List<string>>() ?? new List<string>();
                    //var neighborsObjects = await response.Content.ReadFromJsonAsync<List<GorseItemResponse>>();
                    //return neighborsObjects?.Select(x => x.ItemId).ToList() ?? new List<string>();

                    // 1. نقرأ الرد كـ String عادي جداً
                    var jsonString = await response.Content.ReadAsStringAsync();

                    // 2. نحوله لـ JSON Document عشان نقرأ منه اللي إحنا عايزينه بس
                    using var document = System.Text.Json.JsonDocument.Parse(jsonString);

                    // 3. نلف على المصفوفة اللي راجعة ونسحب قيمة "Id" من كل عنصر
                    var ids = document.RootElement.EnumerateArray()
                        .Select(element => element.GetProperty("Id").GetString())
                        .Where(id => !string.IsNullOrEmpty(id))
                        .ToList();
                    // طباعة للتأكد
                    Console.WriteLine($"\n[GORSE RETURNED]: {string.Join(", ", ids)}\n");
                    return ids!;
                }

                var errorDetail = await response.Content.ReadAsStringAsync();
                _logger.LogCritical($"[GORSE ERROR] URL: {_httpClient.BaseAddress}{targetUrl} | Status: {response.StatusCode} | Detail: {errorDetail}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[CONNECTION ERROR] Failed to hit: {_httpClient.BaseAddress}{targetUrl}");
            }
            return new List<string>();
        }

        // ==========================================
        // HELPER CLASSES
        // ==========================================

        private class GorseItemResponse
        {
            public string ItemId { get; set; } = string.Empty;
        }
    }
}
