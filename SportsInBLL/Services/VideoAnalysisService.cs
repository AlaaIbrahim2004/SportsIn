using SportsInBLL.DTOs.Video_Analysis;
using SportsInBLL.Interfaces;
using SportsInDAL.Data.Entities;
using SportsInDAL.Repositories;
using System.Net.Http.Json;
using System.Text.Json;

namespace SportsInBLL.Services
{
    public class VideoAnalysisService : IVideoAnalysisService
    {
        private readonly HttpClient _httpClient;
        private readonly IUnitOfWork _unitOfWork;

        public VideoAnalysisService(HttpClient httpClient, IUnitOfWork unitOfWork)
        {
            _httpClient = httpClient;
            _unitOfWork = unitOfWork;
            _httpClient.Timeout = TimeSpan.FromMinutes(11);
        }


        public async Task<DrillAnalysis> AnalyzeAndSaveAsync(string videoUrl, double keeperHeight, string userId)
        {
            var aiApiUrl = "https://marwan001-goalkeeper-api.hf.space/analyze";


            var requestPayload = new AiApiRequestDto
            {
                video_url = videoUrl,
                keeper_height_m = keeperHeight
            };
            var jsonString = JsonSerializer.Serialize(requestPayload);
            var content = new StringContent(jsonString, System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(aiApiUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                var errorDetails = await response.Content.ReadAsStringAsync();
                throw new Exception($"AI API Error: {response.StatusCode} - {errorDetails}");
            }

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Failed to analyze video from AI API");
            }

            var aiResult = await response.Content.ReadFromJsonAsync<AiApiResponseDto>();

            if (aiResult?.Status != "success")
            {
                throw new Exception("AI API returned unsuccessful status");
            }

            var drillAnalysis = new DrillAnalysis
            {
                UserId = userId,
                OriginalVideoUrl = videoUrl,
                KeeperHeightMeters = keeperHeight,
                ReactionTimeSec = aiResult.Kpis.ReactionTimeSec,
                MaxExtensionMeters = aiResult.Kpis.MaxExtensionM,
                MaxVelocityKmh = aiResult.Kpis.MaxVelocityKmh,
                DeepestKneeAngleDeg = aiResult.Kpis.DeepestKneeAngleDeg,
                AnalyzedVideoUrl = aiResult.AnalyzedVideoUrl
            };

            await _unitOfWork.GetRepository<DrillAnalysis>().AddAsync(drillAnalysis);
            await _unitOfWork.CompleteAsync();

            return drillAnalysis;
        }

        public async Task<PlayerDrillAnalysis> AnalyzePlayerAndSaveAsync(string videoUrl, string userId)
        {
            var aiApiUrl = "https://marwan001-passing-drill.hf.space/analyze";

            var payload = new
            {
                video_url = videoUrl
            };

            var jsonString = JsonSerializer.Serialize(payload);
            var content = new StringContent(jsonString, System.Text.Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(aiApiUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                var errorDetails = await response.Content.ReadAsStringAsync();
                throw new Exception($"AI API Error: {response.StatusCode} - {errorDetails}");
            }

            var aiResult = await response.Content.ReadFromJsonAsync<PlayerApiResponseDto>();

            if (aiResult?.Status != "success")
            {
                throw new Exception("AI API returned unsuccessful status");
            }

            var playerAnalysis = new PlayerDrillAnalysis
            {
                UserId = userId,
                OriginalVideoUrl = videoUrl,
                DrillDurationSeconds = aiResult.Kpis.DrillDurationSeconds,
                TotalBallTouches = aiResult.Kpis.TotalBallTouches,
                AvgBallSpeedKmh = aiResult.Kpis.AvgBallSpeedKmh,
                AvgPlayerSpeedKmh = aiResult.Kpis.AvgPlayerSpeedKmh,
                AvgRKneeAngleDeg = aiResult.Kpis.AvgRKneeAngleDeg,
                AnalyzedVideoUrl = aiResult.AnalyzedVideoUrl
            };

            await _unitOfWork.GetRepository<PlayerDrillAnalysis>().AddAsync(playerAnalysis);
            await _unitOfWork.CompleteAsync();

            return playerAnalysis;
        }
        public async Task<DribblingDrillAnalysis> AnalyzeDribblingAndSaveAsync(string videoUrl, string userId)
        {
            var aiApiUrl = "https://marwan001-driblling.hf.space/analyze";

            var payload = new { video_url = videoUrl };
            var jsonString = JsonSerializer.Serialize(payload);
            var content = new StringContent(jsonString, System.Text.Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(aiApiUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                var errorDetails = await response.Content.ReadAsStringAsync();
                throw new Exception($"AI API Error: {response.StatusCode} - {errorDetails}");
            }

            var aiResult = await response.Content.ReadFromJsonAsync<DribblingApiResponseDto>();

            if (aiResult?.Status != "success")
            {
                throw new Exception("AI API returned unsuccessful status");
            }

            var dribblingAnalysis = new DribblingDrillAnalysis
            {
                UserId = userId,
                OriginalVideoUrl = videoUrl,
                AnalyzedVideoUrl = aiResult.AnalyzedVideoUrl,
                DrillDurationSeconds = aiResult.Kpis.DrillDurationSeconds,
                TotalTouches = aiResult.Kpis.TotalTouches,
                TouchesPerSecond = aiResult.Kpis.TouchesPerSecond,
                AvgPlayerSpeedKmh = aiResult.Kpis.AvgPlayerSpeedKmh,
                AvgBallDistanceMeters = aiResult.Kpis.AvgBallDistanceMeters,
                HeadUpPercentage = aiResult.Kpis.HeadUpPercentage,
                HipBounceVarianceMeters = aiResult.Kpis.HipBounceVarianceMeters,
                ConePassesForward = aiResult.Kpis.ConePassesForward,
                ConePassesBackward = aiResult.Kpis.ConePassesBackward,
                ConeHits = aiResult.Kpis.ConeHits
            };

            await _unitOfWork.GetRepository<DribblingDrillAnalysis>().AddAsync(dribblingAnalysis);
            await _unitOfWork.CompleteAsync();

            return dribblingAnalysis;
        }
    }
}
