using Microsoft.EntityFrameworkCore;
using SportsInBLL.DTOs;
using SportsInBLL.DTOs.Shared;
using SportsInBLL.DTOs.Video_Analysis;
using SportsInBLL.Interfaces;
using SportsInDAL.Data.Entities;
using SportsInDAL.Data.Entities.Enums;
using SportsInDAL.Data.Entities.Enums.Notifications;
using SportsInDAL.Data.Entities.Enums.Payments;
using SportsInDAL.Data.Entities.Payments;
using SportsInDAL.Data.Entities.VideoAnalysis;
using SportsInDAL.Repositories;
using System.Net.Http.Json;
using System.Text.Json;

namespace SportsInBLL.Services
{
    public class VideoAnalysisService : IVideoAnalysisService
    {
        private readonly HttpClient _httpClient;
        private readonly IUnitOfWork _unitOfWork;
        private readonly INotificationService _notificationService;

        //public decimal AnalysisPrice { get; set; } = 100;

        public VideoAnalysisService(HttpClient httpClient, IUnitOfWork unitOfWork, INotificationService notificationService)
        {
            _httpClient = httpClient;
            _unitOfWork = unitOfWork;
            _notificationService = notificationService;
            _httpClient.Timeout = TimeSpan.FromMinutes(11);
        }
           
        private async Task<bool> TryConsumeVideoAnalysisCreditAsync(string userId)
        {
            var activeSub = await _unitOfWork.GetRepository<UserSubscription>().GetQueryable()
                .Where(s => s.AppUserId == userId && s.IsActive && s.EndDate > DateTime.UtcNow)
                .OrderByDescending(s => s.StartDate)
                .Select(s => new
                {
                    s.Id,
                    s.VideoAnalysisUsedThisMonth,
                    MonthlyLimit = s.SubscriptionPlan.MonthlyVideoAnalysisLimit
                })
                .FirstOrDefaultAsync();

            if (activeSub != null && (activeSub.MonthlyLimit == -1 ||
                activeSub.VideoAnalysisUsedThisMonth < activeSub.MonthlyLimit))
            {
                var subToUpdate = await _unitOfWork.GetRepository<UserSubscription>().GetByIdAsync(activeSub.Id);
                if (subToUpdate != null)
                {
                    subToUpdate.VideoAnalysisUsedThisMonth++;
                    return true;
                }
            }

            return false;
        }


        public async Task<DrillAnalysis> AnalyzeAndSaveAsync(string videoUrl, double keeperHeight, string analystId, string targetUserId)
        {
            bool isCoveredByPackage = await TryConsumeVideoAnalysisCreditAsync(analystId);

            var drillAnalysis = new DrillAnalysis
            {
                Id = Guid.NewGuid(),
                UserId = targetUserId,
                CreatedByUserId = analystId,
                OriginalVideoUrl = videoUrl,
                KeeperHeightMeters = keeperHeight,
                IsPaid = isCoveredByPackage,
                AnalyzedVideoUrl = null
            };

            if (!isCoveredByPackage)
            {
                await _unitOfWork.GetRepository<DrillAnalysis>().AddAsync(drillAnalysis);

                //await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
                //{
                //    ActionType = ActivityAction.Goalkeeper,
                //    EntityType = ActivityEntity.VideoAnalysis,
                //    EntityId = drillAnalysis.Id.ToString(),
                //    AppUserId = analystId,
                //    AdditionalInfo = isCoveredByPackage ? "Analysis via Package" : "Awaiting Payment"
                //});

                await _unitOfWork.CompleteAsync();

                //throw new InvalidOperationException("We apologize, your current analysis allowance has expired. The record is saved; please proceed to individual payment to start analysis.");

                return drillAnalysis;
            }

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


            drillAnalysis.ReactionTimeSec = aiResult.Kpis.ReactionTimeSec;
            drillAnalysis.MaxExtensionMeters = aiResult.Kpis.MaxExtensionM;
            drillAnalysis.MaxVelocityKmh = aiResult.Kpis.MaxVelocityKmh;
            drillAnalysis.DeepestKneeAngleDeg = aiResult.Kpis.DeepestKneeAngleDeg;
            drillAnalysis.AnalyzedVideoUrl = aiResult.AnalyzedVideoUrl;


            await _unitOfWork.GetRepository<DrillAnalysis>().AddAsync(drillAnalysis);

            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                ActionType = ActivityAction.Goalkeeper,
                EntityType = ActivityEntity.VideoAnalysis,
                EntityId = drillAnalysis.Id.ToString(),
                AppUserId = analystId,
                AdditionalInfo = isCoveredByPackage ? "Analysis via Package" : "Awaiting Payment"
            });

            //await _unitOfWork.CompleteAsync();
            // 1. نضرب في الداتا بيز ونتأكد إنها رجعت رقم أكبر من الصفر
            var isSaved = await _unitOfWork.CompleteAsync() > 0;

            // 2. نبعت الإشعار لصاحب التحليل (اللي مستني النتيجة)
            if (isSaved)
            {
                await _notificationService.SendNotificationAsync(
                    receiverIds: new List<string> { analystId }, // 👈 التعديل هنا: الإشعار رايح للمحلل
                    senderId: analystId, // (ممكن تخليها سيستم أو تسيبها كده حسب ما الفلاتر بيهندل الإشعارات الذاتية)
                    title: "Analysis Ready! 📊",
                    body: "The video analysis you requested is completely done.",
                    type: NotificationType.AnalysisCompleted,
                    relatedEntityId: drillAnalysis.Id.ToString() // متنساش تغير دي حسب الكيان (player/match/dribbling)
                );
            }

            return drillAnalysis;
        }

        public async Task<PlayerDrillAnalysis> AnalyzePlayerAndSaveAsync(string videoUrl, string analystId, string targetUserId)
        {
            bool isCoveredByPackage = await TryConsumeVideoAnalysisCreditAsync(analystId);

            var playerAnalysis = new PlayerDrillAnalysis
            {
                Id = Guid.NewGuid(),
                UserId = targetUserId,
                CreatedByUserId = analystId,
                OriginalVideoUrl = videoUrl,
                IsPaid = isCoveredByPackage,
                AnalyzedVideoUrl = null
            };

            if (!isCoveredByPackage)
            {
                await _unitOfWork.GetRepository<PlayerDrillAnalysis>().AddAsync(playerAnalysis);

                //await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
                //{
                //    ActionType = ActivityAction.Passing,
                //    EntityType = ActivityEntity.VideoAnalysis,
                //    EntityId = playerAnalysis.Id.ToString(),
                //    AppUserId = analystId,
                //    AdditionalInfo = isCoveredByPackage ? "Analysis via Package" : "Awaiting Payment"
                //});

                await _unitOfWork.CompleteAsync();

                //throw new InvalidOperationException("We apologize, your current analysis allowance has expired. The record is saved; please proceed to individual payment to start analysis.");

                return playerAnalysis;
            }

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


            playerAnalysis.DrillDurationSeconds = aiResult.Kpis.DrillDurationSeconds;
            playerAnalysis.TotalBallTouches = aiResult.Kpis.TotalBallTouches;
            playerAnalysis.AvgBallSpeedKmh = aiResult.Kpis.AvgBallSpeedKmh;
            playerAnalysis.AvgPlayerSpeedKmh = aiResult.Kpis.AvgPlayerSpeedKmh;
            playerAnalysis.AvgRKneeAngleDeg = aiResult.Kpis.AvgRKneeAngleDeg;
            playerAnalysis.AnalyzedVideoUrl = aiResult.AnalyzedVideoUrl;


            await _unitOfWork.GetRepository<PlayerDrillAnalysis>().AddAsync(playerAnalysis);

            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                ActionType = ActivityAction.Passing,
                EntityType = ActivityEntity.VideoAnalysis,
                EntityId = playerAnalysis.Id.ToString(),
                AppUserId = analystId,
                AdditionalInfo = isCoveredByPackage ? "Analysis via Package" : "Awaiting Payment"
            });

            // 1. نضرب في الداتا بيز ونتأكد إنها رجعت رقم أكبر من الصفر
            var isSaved = await _unitOfWork.CompleteAsync() > 0;

            // 2. نبعت الإشعار لصاحب التحليل (اللي مستني النتيجة)
            if (isSaved)
            {
                await _notificationService.SendNotificationAsync(
                    receiverIds: new List<string> { analystId }, // 👈 التعديل هنا: الإشعار رايح للمحلل
                    senderId: analystId, // (ممكن تخليها سيستم أو تسيبها كده حسب ما الفلاتر بيهندل الإشعارات الذاتية)
                    title: "Analysis Ready! 📊",
                    body: "The video analysis you requested is completely done.",
                    type: NotificationType.AnalysisCompleted,
                    relatedEntityId: playerAnalysis.Id.ToString() // متنساش تغير دي حسب الكيان (player/match/dribbling)
                );
            }

            return playerAnalysis;
        }

        public async Task<DribblingDrillAnalysis> AnalyzeDribblingAndSaveAsync(string videoUrl, string analystId, string targetUserId)
        {
            bool isCoveredByPackage = await TryConsumeVideoAnalysisCreditAsync(analystId);

            var dribblingAnalysis = new DribblingDrillAnalysis
            {
                Id = Guid.NewGuid(),
                UserId = targetUserId,
                CreatedByUserId = analystId,
                OriginalVideoUrl = videoUrl,
                IsPaid = isCoveredByPackage,
                AnalyzedVideoUrl = null
            };

            if (!isCoveredByPackage)
            {
                await _unitOfWork.GetRepository<DribblingDrillAnalysis>().AddAsync(dribblingAnalysis);

                //await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
                //{
                //    ActionType = ActivityAction.Dribbling,
                //    EntityType = ActivityEntity.VideoAnalysis,
                //    EntityId = dribblingAnalysis.Id.ToString(),
                //    AppUserId = analystId,
                //    AdditionalInfo = isCoveredByPackage ? "Analysis via Package" : "Awaiting Payment"
                //});

                await _unitOfWork.CompleteAsync();
                //throw new InvalidOperationException("We apologize, your current analysis allowance has expired. The record is saved; please proceed to individual payment to start analysis.");

                return dribblingAnalysis;
            }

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


            dribblingAnalysis.AnalyzedVideoUrl = aiResult.AnalyzedVideoUrl;
            dribblingAnalysis.DrillDurationSeconds = aiResult.Kpis.DrillDurationSeconds;
            dribblingAnalysis.TotalTouches = aiResult.Kpis.TotalTouches;
            dribblingAnalysis.TouchesPerSecond = aiResult.Kpis.TouchesPerSecond;
            dribblingAnalysis.AvgPlayerSpeedKmh = aiResult.Kpis.AvgPlayerSpeedKmh;
            dribblingAnalysis.AvgBallDistanceMeters = aiResult.Kpis.AvgBallDistanceMeters;
            dribblingAnalysis.HeadUpPercentage = aiResult.Kpis.HeadUpPercentage;
            dribblingAnalysis.HipBounceVarianceMeters = aiResult.Kpis.HipBounceVarianceMeters;
            dribblingAnalysis.ConePassesForward = aiResult.Kpis.ConePassesForward;
            dribblingAnalysis.ConePassesBackward = aiResult.Kpis.ConePassesBackward;
            dribblingAnalysis.ConeHits = aiResult.Kpis.ConeHits;


            await _unitOfWork.GetRepository<DribblingDrillAnalysis>().AddAsync(dribblingAnalysis);

            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                ActionType = ActivityAction.Dribbling,
                EntityType = ActivityEntity.VideoAnalysis,
                EntityId = dribblingAnalysis.Id.ToString(),
                AppUserId = analystId,
                AdditionalInfo = isCoveredByPackage ? "Analysis via Package" : "Awaiting Payment"
            });

            // 1. نضرب في الداتا بيز ونتأكد إنها رجعت رقم أكبر من الصفر
            var isSaved = await _unitOfWork.CompleteAsync() > 0;

            // 2. نبعت الإشعار لصاحب التحليل (اللي مستني النتيجة)
            if (isSaved)
            {
                await _notificationService.SendNotificationAsync(
                    receiverIds: new List<string> { analystId }, // 👈 التعديل هنا: الإشعار رايح للمحلل
                    senderId: analystId, // (ممكن تخليها سيستم أو تسيبها كده حسب ما الفلاتر بيهندل الإشعارات الذاتية)
                    title: "Analysis Ready! 📊",
                    body: "The video analysis you requested is completely done.",
                    type: NotificationType.AnalysisCompleted,
                    relatedEntityId: dribblingAnalysis.Id.ToString() // متنساش تغير دي حسب الكيان (player/match/dribbling)
                );
            }

            return dribblingAnalysis;
        }

        public async Task<MatchAnalysis> AnalyzeMatchAndSaveAsync(string videoUrl, string analystId, string targetUserId)
        {
            bool isCoveredByPackage = await TryConsumeVideoAnalysisCreditAsync(analystId);

            var matchAnalysis = new MatchAnalysis
            {
                Id = Guid.NewGuid(),
                UserId = targetUserId,
                CreatedByUserId = analystId,
                OriginalVideoUrl = videoUrl,
                IsPaid = isCoveredByPackage,
                AnalyzedVideoUrl = null
            };

            if (!isCoveredByPackage)
            {
                await _unitOfWork.GetRepository<MatchAnalysis>().AddAsync(matchAnalysis);

                //await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
                //{
                //    ActionType = ActivityAction.Match,
                //    EntityType = ActivityEntity.VideoAnalysis,
                //    EntityId = matchAnalysis.Id.ToString(),
                //    AppUserId = analystId,
                //    AdditionalInfo = isCoveredByPackage ? "Analysis via Package" : "Awaiting Payment"
                //});

                await _unitOfWork.CompleteAsync();

                //throw new InvalidOperationException("We apologize, your current analysis allowance has expired. The record is saved; please proceed to individual payment to start analysis.");

                return matchAnalysis;
            }

            var aiApiUrl = "https://marwan001-football-match.hf.space/analyze";

            var payload = new { video_url = videoUrl };
            var jsonString = JsonSerializer.Serialize(payload);
            var content = new StringContent(jsonString, System.Text.Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(aiApiUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                var errorDetails = await response.Content.ReadAsStringAsync();
                throw new Exception($"AI API Error (Match): {response.StatusCode} - {errorDetails}");
            }

            var aiResult = await response.Content.ReadFromJsonAsync<MatchApiResponseDto>();

            if (aiResult?.Status != "success")
            {
                throw new Exception("AI Match API returned unsuccessful status");
            }


            matchAnalysis.AnalyzedVideoUrl = aiResult.AnalyzedVideoUrl;

            matchAnalysis.Team1Possession = aiResult.Kpis.MatchSummary.Possession.GetValueOrDefault("Team_1");
            matchAnalysis.Team2Possession = aiResult.Kpis.MatchSummary.Possession.GetValueOrDefault("Team_2");

            matchAnalysis.Team1DistanceCoveredKm = aiResult.Kpis.MatchSummary.TeamPerformance.GetValueOrDefault("Team_1")?.DistanceCoveredKm ?? 0;
            matchAnalysis.Team1TopSpeedKmh = aiResult.Kpis.MatchSummary.TeamPerformance.GetValueOrDefault("Team_1")?.TopSpeedKmh ?? 0;

            matchAnalysis.Team2DistanceCoveredKm = aiResult.Kpis.MatchSummary.TeamPerformance.GetValueOrDefault("Team_2")?.DistanceCoveredKm ?? 0;
            matchAnalysis.Team2TopSpeedKmh = aiResult.Kpis.MatchSummary.TeamPerformance.GetValueOrDefault("Team_2")?.TopSpeedKmh ?? 0;

            matchAnalysis.TopSprintSpeed = aiResult.Kpis.MatchSummary.Highlights.TopSprintSpeed;
            matchAnalysis.TotalFrames = aiResult.Kpis.VideoInfo.TotalFrames;


            await _unitOfWork.GetRepository<MatchAnalysis>().AddAsync(matchAnalysis);

            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                ActionType = ActivityAction.Match,
                EntityType = ActivityEntity.VideoAnalysis,
                EntityId = matchAnalysis.Id.ToString(),
                AppUserId = analystId,
                AdditionalInfo = isCoveredByPackage ? "Analysis via Package" : "Awaiting Payment"
            });

            // 1. نضرب في الداتا بيز ونتأكد إنها رجعت رقم أكبر من الصفر
            var isSaved = await _unitOfWork.CompleteAsync() > 0;

            // 2. نبعت الإشعار لصاحب التحليل (اللي مستني النتيجة)
            if (isSaved)
            {
                await _notificationService.SendNotificationAsync(
                    receiverIds: new List<string> { analystId }, // 👈 التعديل هنا: الإشعار رايح للمحلل
                    senderId: analystId, // (ممكن تخليها سيستم أو تسيبها كده حسب ما الفلاتر بيهندل الإشعارات الذاتية)
                    title: "Analysis Ready! 📊",
                    body: "The video analysis you requested is completely done.",
                    type: NotificationType.AnalysisCompleted,
                    relatedEntityId: matchAnalysis.Id.ToString() // متنساش تغير دي حسب الكيان (player/match/dribbling)
                );
            }

            return matchAnalysis;
        }

        public async Task<PagedResultDto<UserSummaryDto>> GetMyAnalyzedUsersPagedAsync(string analystId, int pageNumber = 1, int pageSize = 10)
        {
            var q1 = _unitOfWork.GetRepository<DrillAnalysis>().GetQueryable().Where(a => a.CreatedByUserId == analystId && !a.IsDeleted).Select(a => a.UserId);
            var q2 = _unitOfWork.GetRepository<PlayerDrillAnalysis>().GetQueryable().Where(a => a.CreatedByUserId == analystId && !a.IsDeleted).Select(a => a.UserId);
            var q3 = _unitOfWork.GetRepository<DribblingDrillAnalysis>().GetQueryable().Where(a => a.CreatedByUserId == analystId && !a.IsDeleted).Select(a => a.UserId);
            var q4 = _unitOfWork.GetRepository<MatchAnalysis>().GetQueryable().Where(a => a.CreatedByUserId == analystId && !a.IsDeleted).Select(a => a.UserId);

            var allTargetIds = q1.Union(q2).Union(q3).Union(q4).Distinct();

            var totalCount = await allTargetIds.CountAsync();

            var users = await _unitOfWork.GetRepository<AppUser>().GetQueryable()
                .Where(u => allTargetIds.Contains(u.Id))
                .Select(u => new UserSummaryDto
                {
                    UserId = u.Id,
                    FullName = u.Name.FirstName + " " + u.Name.SecondName,
                    ProfilePictureUrl = u.ProfilePicture
                })
                .ToListAsync();

            var pagedUsers = users
                .OrderByDescending(u => u.UserId == analystId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PagedResultDto<UserSummaryDto>
            {
                Items = pagedUsers,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<PagedResultDto<AnalysisSummaryDto>> GetAnalysesForTargetPagedAsync(string analystId, string targetUserId, bool? isPaid = null, int pageNumber = 1, int pageSize = 10)
        {
            var goalkeeper = _unitOfWork.GetRepository<DrillAnalysis>().GetQueryable()
                .Where(a => a.CreatedByUserId == analystId && a.UserId == targetUserId && (!isPaid.HasValue || a.IsPaid == isPaid.Value) && !a.IsDeleted)
                .Select(a => new AnalysisSummaryDto
                {
                    Id = a.Id.ToString(),
                    Type = "Goalkeeper",
                    CreatedAt = a.CreatedAt,
                    OriginalVideoUrl = a.OriginalVideoUrl,
                    AnalyzedVideoUrl = a.AnalyzedVideoUrl,
                    IsPaid = a.IsPaid,
                    Player = new
                    {
                        UserId = a.UserId,
                        FullName = a.User.Name.FirstName + " " + a.User.Name.SecondName,
                        ProfilePicture = a.User.ProfilePicture
                    },
                    Analyst = new
                    {
                        UserId = a.CreatedByUserId,
                        FullName = a.CreatedByUser.Name.FirstName + " " + a.CreatedByUser.Name.SecondName,
                        ProfilePicture = a.CreatedByUser.ProfilePicture
                    }
                });

            var player = _unitOfWork.GetRepository<PlayerDrillAnalysis>().GetQueryable()
                .Where(a => a.CreatedByUserId == analystId && a.UserId == targetUserId && (!isPaid.HasValue || a.IsPaid == isPaid.Value) && !a.IsDeleted)
                .Select(a => new AnalysisSummaryDto
                {
                    Id = a.Id.ToString(),
                    Type = "Passing",
                    CreatedAt = a.CreatedAt,
                    OriginalVideoUrl = a.OriginalVideoUrl,
                    AnalyzedVideoUrl = a.AnalyzedVideoUrl,
                    IsPaid = a.IsPaid,
                    Player = new
                    {
                        UserId = a.UserId,
                        FullName = a.User.Name.FirstName + " " + a.User.Name.SecondName,
                        ProfilePicture = a.User.ProfilePicture
                    },
                    Analyst = new
                    {
                        UserId = a.CreatedByUserId,
                        FullName = a.CreatedByUser.Name.FirstName + " " + a.CreatedByUser.Name.SecondName,
                        ProfilePicture = a.CreatedByUser.ProfilePicture
                    }
                });

            var dribbling = _unitOfWork.GetRepository<DribblingDrillAnalysis>().GetQueryable()
                .Where(a => a.CreatedByUserId == analystId && a.UserId == targetUserId && (!isPaid.HasValue || a.IsPaid == isPaid.Value) && !a.IsDeleted)
                .Select(a => new AnalysisSummaryDto
                {
                    Id = a.Id.ToString(),
                    Type = "Dribbling",
                    CreatedAt = a.CreatedAt,
                    OriginalVideoUrl = a.OriginalVideoUrl,
                    AnalyzedVideoUrl = a.AnalyzedVideoUrl,
                    IsPaid = a.IsPaid,
                    Player = new
                    {
                        UserId = a.UserId,
                        FullName = a.User.Name.FirstName + " " + a.User.Name.SecondName,
                        ProfilePicture = a.User.ProfilePicture
                    },
                    Analyst = new
                    {
                        UserId = a.CreatedByUserId,
                        FullName = a.CreatedByUser.Name.FirstName + " " + a.CreatedByUser.Name.SecondName,
                        ProfilePicture = a.CreatedByUser.ProfilePicture
                    }
                });

            var match = _unitOfWork.GetRepository<MatchAnalysis>().GetQueryable()
                .Where(a => a.CreatedByUserId == analystId && a.UserId == targetUserId && (!isPaid.HasValue || a.IsPaid == isPaid.Value) && !a.IsDeleted)
                .Select(a => new AnalysisSummaryDto
                {
                    Id = a.Id.ToString(),
                    Type = "Match",
                    CreatedAt = a.CreatedAt,
                    OriginalVideoUrl = a.OriginalVideoUrl,
                    AnalyzedVideoUrl = a.AnalyzedVideoUrl,
                    IsPaid = a.IsPaid,
                    Player = new
                    {
                        UserId = a.UserId,
                        FullName = a.User.Name.FirstName + " " + a.User.Name.SecondName,
                        ProfilePicture = a.User.ProfilePicture
                    },
                    Analyst = new
                    {
                        UserId = a.CreatedByUserId,
                        FullName = a.CreatedByUser.Name.FirstName + " " + a.CreatedByUser.Name.SecondName,
                        ProfilePicture = a.CreatedByUser.ProfilePicture
                    }
                });

            var combinedQuery = goalkeeper.Union(player).Union(dribbling).Union(match);

            var totalCount = await combinedQuery.CountAsync();

            var items = await combinedQuery
                .OrderByDescending(a => a.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResultDto<AnalysisSummaryDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<PagedResultDto<AnalysisSummaryDto>> GetSelfAnalysesPagedAsync(string userId, int pageNumber = 1, int pageSize = 10)
        {

            var goalkeeper = _unitOfWork.GetRepository<DrillAnalysis>().GetQueryable()
                .Where(a => a.UserId == userId && a.CreatedByUserId == userId && a.IsPaid && !a.IsDeleted)
                .Select(a => new AnalysisSummaryDto
                {
                    Id = a.Id.ToString(),
                    Type = "Goalkeeper",
                    CreatedAt = a.CreatedAt,
                    OriginalVideoUrl = a.OriginalVideoUrl,
                    AnalyzedVideoUrl = a.AnalyzedVideoUrl,
                    IsPaid = a.IsPaid,
                    Player = new
                    {
                        UserId = a.UserId,
                        FullName = a.User.Name.FirstName + " " + a.User.Name.SecondName,
                        ProfilePicture = a.User.ProfilePicture
                    },
                    Analyst = new
                    {
                        UserId = a.CreatedByUserId,
                        FullName = a.CreatedByUser.Name.FirstName + " " + a.CreatedByUser.Name.SecondName,
                        ProfilePicture = a.CreatedByUser.ProfilePicture
                    }
                });

            var passing = _unitOfWork.GetRepository<PlayerDrillAnalysis>().GetQueryable()
                .Where(a => a.UserId == userId && a.CreatedByUserId == userId && a.IsPaid && !a.IsDeleted)
                .Select(a => new AnalysisSummaryDto
                {
                    Id = a.Id.ToString(),
                    Type = "Passing",
                    CreatedAt = a.CreatedAt,
                    OriginalVideoUrl = a.OriginalVideoUrl,
                    AnalyzedVideoUrl = a.AnalyzedVideoUrl,
                    IsPaid = a.IsPaid,
                    Player = new
                    {
                        UserId = a.UserId,
                        FullName = a.User.Name.FirstName + " " + a.User.Name.SecondName,
                        ProfilePicture = a.User.ProfilePicture
                    },
                    Analyst = new
                    {
                        UserId = a.CreatedByUserId,
                        FullName = a.CreatedByUser.Name.FirstName + " " + a.CreatedByUser.Name.SecondName,
                        ProfilePicture = a.CreatedByUser.ProfilePicture
                    }
                });

            var dribbling = _unitOfWork.GetRepository<DribblingDrillAnalysis>().GetQueryable()
                .Where(a => a.UserId == userId && a.CreatedByUserId == userId && a.IsPaid && !a.IsDeleted)
                .Select(a => new AnalysisSummaryDto
                {
                    Id = a.Id.ToString(),
                    Type = "Dribbling",
                    CreatedAt = a.CreatedAt,
                    OriginalVideoUrl = a.OriginalVideoUrl,
                    AnalyzedVideoUrl = a.AnalyzedVideoUrl,
                    IsPaid = a.IsPaid,
                    Player = new
                    {
                        UserId = a.UserId,
                        FullName = a.User.Name.FirstName + " " + a.User.Name.SecondName,
                        ProfilePicture = a.User.ProfilePicture
                    },
                    Analyst = new
                    {
                        UserId = a.CreatedByUserId,
                        FullName = a.CreatedByUser.Name.FirstName + " " + a.CreatedByUser.Name.SecondName,
                        ProfilePicture = a.CreatedByUser.ProfilePicture
                    }
                });

            var match = _unitOfWork.GetRepository<MatchAnalysis>().GetQueryable()
                .Where(a => a.UserId == userId && a.CreatedByUserId == userId && a.IsPaid && !a.IsDeleted)
                .Select(a => new AnalysisSummaryDto
                {
                    Id = a.Id.ToString(),
                    Type = "Match",
                    CreatedAt = a.CreatedAt,
                    OriginalVideoUrl = a.OriginalVideoUrl,
                    AnalyzedVideoUrl = a.AnalyzedVideoUrl,
                    IsPaid = a.IsPaid,
                    Player = new
                    {
                        UserId = a.UserId,
                        FullName = a.User.Name.FirstName + " " + a.User.Name.SecondName,
                        ProfilePicture = a.User.ProfilePicture
                    },
                    Analyst = new
                    {
                        UserId = a.CreatedByUserId,
                        FullName = a.CreatedByUser.Name.FirstName + " " + a.CreatedByUser.Name.SecondName,
                        ProfilePicture = a.CreatedByUser.ProfilePicture
                    }
                });

            var combinedQuery = goalkeeper.Union(passing).Union(dribbling).Union(match);

            var totalCount = await combinedQuery.CountAsync();
            var items = await combinedQuery
                .OrderByDescending(a => a.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResultDto<AnalysisSummaryDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<PagedResultDto<AnalysisSummaryDto>> GetMyLibrarySearchPagedAsync(string analystId, string? searchTerm, string? drillType, int page = 1, int size = 10)
        {
            var q1 = _unitOfWork.GetRepository<DrillAnalysis>().GetQueryable().Where(a => a.CreatedByUserId == analystId && !a.IsDeleted);
            var q2 = _unitOfWork.GetRepository<PlayerDrillAnalysis>().GetQueryable().Where(a => a.CreatedByUserId == analystId && !a.IsDeleted);
            var q3 = _unitOfWork.GetRepository<DribblingDrillAnalysis>().GetQueryable().Where(a => a.CreatedByUserId == analystId && !a.IsDeleted);
            var q4 = _unitOfWork.GetRepository<MatchAnalysis>().GetQueryable().Where(a => a.CreatedByUserId == analystId && !a.IsDeleted);

            var combined = ApplyFiltersAndUnion(q1, q2, q3, q4, searchTerm, drillType);

            var totalCount = await combined.CountAsync();
            var items = await combined.OrderByDescending(a => a.CreatedAt).Skip((page - 1) * size).Take(size).ToListAsync();

            return new PagedResultDto<AnalysisSummaryDto> { Items = items, TotalCount = totalCount, PageNumber = page, PageSize = size };
        }

        public async Task<PagedResultDto<AnalysisSummaryDto>> GetPublicTalentsSearchPagedAsync(string? userId, string? searchTerm, string? drillType, int page, int size)
        {
            var q1 = _unitOfWork.GetRepository<DrillAnalysis>().GetQueryable().Where(a => a.UserId == a.CreatedByUserId && a.IsPaid && !a.IsDeleted);
            var q2 = _unitOfWork.GetRepository<PlayerDrillAnalysis>().GetQueryable().Where(a => a.UserId == a.CreatedByUserId && a.IsPaid && !a.IsDeleted);
            var q3 = _unitOfWork.GetRepository<DribblingDrillAnalysis>().GetQueryable().Where(a => a.UserId == a.CreatedByUserId && a.IsPaid && !a.IsDeleted);
            var q4 = _unitOfWork.GetRepository<MatchAnalysis>().GetQueryable().Where(a => a.UserId == a.CreatedByUserId && a.IsPaid && !a.IsDeleted);

            var combined = ApplyFiltersAndUnion(q1, q2, q3, q4, searchTerm, drillType);

            var totalCount = await combined.CountAsync();
            var items = await combined.OrderByDescending(a => a.CreatedAt).Skip((page - 1) * size).Take(size).ToListAsync();

            if (!string.IsNullOrEmpty(userId))
            {
                await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
                {
                    ActionType = ActivityAction.Search,
                    EntityType = ActivityEntity.VideoAnalysis,
                    AppUserId = userId,
                    AdditionalInfo = $"Search Public Talents - Term: {searchTerm ?? "None"}, Type: {drillType ?? "All"}"
                });

                await _unitOfWork.CompleteAsync();
            }

            return new PagedResultDto<AnalysisSummaryDto> { Items = items, TotalCount = totalCount, PageNumber = page, PageSize = size };
        }

        private IQueryable<AnalysisSummaryDto> ApplyFiltersAndUnion(
        IQueryable<DrillAnalysis> q1,
        IQueryable<PlayerDrillAnalysis> q2,
        IQueryable<DribblingDrillAnalysis> q3,
        IQueryable<MatchAnalysis> q4,
        string? searchTerm,
        string? drillType)
        {
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLower().Trim();
                q1 = q1.Where(a => a.User.Name.FirstName.ToLower().Contains(searchTerm) || a.User.Name.SecondName.ToLower().Contains(searchTerm));
                q2 = q2.Where(a => a.User.Name.FirstName.ToLower().Contains(searchTerm) || a.User.Name.SecondName.ToLower().Contains(searchTerm));
                q3 = q3.Where(a => a.User.Name.FirstName.ToLower().Contains(searchTerm) || a.User.Name.SecondName.ToLower().Contains(searchTerm));
                q4 = q4.Where(a => a.User.Name.FirstName.ToLower().Contains(searchTerm) || a.User.Name.SecondName.ToLower().Contains(searchTerm));
            }

            var d1 = q1.Select(a => new AnalysisSummaryDto
            {
                Id = a.Id.ToString(),
                Type = "Goalkeeper",
                CreatedAt = a.CreatedAt,
                OriginalVideoUrl = a.OriginalVideoUrl,
                AnalyzedVideoUrl = a.AnalyzedVideoUrl,
                IsPaid = a.IsPaid,
                Player = new
                {
                    UserId = a.UserId,
                    FullName = a.User.Name.FirstName + " " + a.User.Name.SecondName,
                    ProfilePicture = a.User.ProfilePicture
                },
                Analyst = new
                {
                    UserId = a.CreatedByUserId,
                    FullName = a.CreatedByUser.Name.FirstName + " " + a.CreatedByUser.Name.SecondName,
                    ProfilePicture = a.CreatedByUser.ProfilePicture
                }
            });

            var d2 = q2.Select(a => new AnalysisSummaryDto
            {
                Id = a.Id.ToString(),
                Type = "Passing",
                CreatedAt = a.CreatedAt,
                OriginalVideoUrl = a.OriginalVideoUrl,
                AnalyzedVideoUrl = a.AnalyzedVideoUrl,
                IsPaid = a.IsPaid,
                Player = new
                {
                    UserId = a.UserId,
                    FullName = a.User.Name.FirstName + " " + a.User.Name.SecondName,
                    ProfilePicture = a.User.ProfilePicture
                },
                Analyst = new
                {
                    UserId = a.CreatedByUserId,
                    FullName = a.CreatedByUser.Name.FirstName + " " + a.CreatedByUser.Name.SecondName,
                    ProfilePicture = a.CreatedByUser.ProfilePicture
                }
            });

            var d3 = q3.Select(a => new AnalysisSummaryDto
            {
                Id = a.Id.ToString(),
                Type = "Dribbling",
                CreatedAt = a.CreatedAt,
                OriginalVideoUrl = a.OriginalVideoUrl,
                AnalyzedVideoUrl = a.AnalyzedVideoUrl,
                IsPaid = a.IsPaid,
                Player = new
                {
                    UserId = a.UserId,
                    FullName = a.User.Name.FirstName + " " + a.User.Name.SecondName,
                    ProfilePicture = a.User.ProfilePicture
                },
                Analyst = new
                {
                    UserId = a.CreatedByUserId,
                    FullName = a.CreatedByUser.Name.FirstName + " " + a.CreatedByUser.Name.SecondName,
                    ProfilePicture = a.CreatedByUser.ProfilePicture
                }
            });

            var d4 = q4.Select(a => new AnalysisSummaryDto
            {
                Id = a.Id.ToString(),
                Type = "Match",
                CreatedAt = a.CreatedAt,
                OriginalVideoUrl = a.OriginalVideoUrl,
                AnalyzedVideoUrl = a.AnalyzedVideoUrl,
                IsPaid = a.IsPaid,
                Player = new
                {
                    UserId = a.UserId,
                    FullName = a.User.Name.FirstName + " " + a.User.Name.SecondName,
                    ProfilePicture = a.User.ProfilePicture
                },
                Analyst = new
                {
                    UserId = a.CreatedByUserId,
                    FullName = a.CreatedByUser.Name.FirstName + " " + a.CreatedByUser.Name.SecondName,
                    ProfilePicture = a.CreatedByUser.ProfilePicture
                }
            });

            if (!string.IsNullOrWhiteSpace(drillType))
            {
                d1 = d1.Where(x => x.Type == drillType);
                d2 = d2.Where(x => x.Type == drillType);
                d3 = d3.Where(x => x.Type == drillType);
                d4 = d4.Where(x => x.Type == drillType);
            }

            return d1.Union(d2).Union(d3).Union(d4);
        }

        public async Task<object> ExecuteAnalysisByTransactionAsync(string gatewayTransactionId)
        {
            var transaction = await _unitOfWork.GetRepository<Transaction>().GetQueryable()
                .FirstOrDefaultAsync(t => t.GatewayTransactionId == gatewayTransactionId);

            if (transaction == null || transaction.Status != TransactionStatus.Completed)
                throw new Exception("Valid and completed transaction not found.");

            if (!Guid.TryParse(transaction.TargetId, out Guid analysisId))
                throw new Exception("Invalid Analysis ID format.");

            // (Goalkeeper) ---
            var drillRepo = _unitOfWork.GetRepository<DrillAnalysis>();
            var drill = await drillRepo.GetByIdAsync(analysisId);
            if (drill != null && !drill.IsDeleted)
            {
                var aiResult = await CallAiApiAsync<AiApiResponseDto>("https://marwan001-goalkeeper-api.hf.space/analyze",
                    new { video_url = drill.OriginalVideoUrl, keeper_height_m = drill.KeeperHeightMeters });

                drill.ReactionTimeSec = aiResult.Kpis.ReactionTimeSec;
                drill.MaxExtensionMeters = aiResult.Kpis.MaxExtensionM;
                drill.MaxVelocityKmh = aiResult.Kpis.MaxVelocityKmh;
                drill.DeepestKneeAngleDeg = aiResult.Kpis.DeepestKneeAngleDeg;
                drill.AnalyzedVideoUrl = aiResult.AnalyzedVideoUrl;
                drill.IsPaid = true;

                drillRepo.Update(drill);

                await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
                {
                    ActionType = ActivityAction.Goalkeeper,
                    EntityType = ActivityEntity.VideoAnalysis,
                    EntityId = analysisId.ToString(),
                    AppUserId = transaction.AppUserId,
                    AdditionalInfo = "Paid Analysis Executed via Transaction"
                });
                var isSaved = await _unitOfWork.CompleteAsync() > 0;
                if (isSaved)
                {
                    await _notificationService.SendNotificationAsync(
                        receiverIds: new List<string> { transaction.AppUserId },
                        senderId: transaction.AppUserId,
                        title: "Analysis Ready! 📊",
                        body: "Your paid Goalkeeper analysis is completely done.",
                        type: NotificationType.AnalysisCompleted,
                        relatedEntityId: analysisId.ToString()
                    );
                }
                return drill;
            }

            // (Passing) ---
            var playerRepo = _unitOfWork.GetRepository<PlayerDrillAnalysis>();
            var player = await playerRepo.GetByIdAsync(analysisId);
            if (player != null && !player.IsDeleted)
            {
                var aiResult = await CallAiApiAsync<PlayerApiResponseDto>("https://marwan001-passing-drill.hf.space/analyze",
                    new { video_url = player.OriginalVideoUrl });

                player.DrillDurationSeconds = aiResult.Kpis.DrillDurationSeconds;
                player.TotalBallTouches = aiResult.Kpis.TotalBallTouches;
                player.AvgBallSpeedKmh = aiResult.Kpis.AvgBallSpeedKmh;
                player.AvgPlayerSpeedKmh = aiResult.Kpis.AvgPlayerSpeedKmh;
                player.AvgRKneeAngleDeg = aiResult.Kpis.AvgRKneeAngleDeg;
                player.AnalyzedVideoUrl = aiResult.AnalyzedVideoUrl;
                player.IsPaid = true;

                playerRepo.Update(player);

                await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
                {
                    ActionType = ActivityAction.Passing,
                    EntityType = ActivityEntity.VideoAnalysis,
                    EntityId = analysisId.ToString(),
                    AppUserId = transaction.AppUserId,
                    AdditionalInfo = "Paid Analysis Executed via Transaction"
                });
                var isSaved = await _unitOfWork.CompleteAsync() > 0;
                if (isSaved)
                {
                    await _notificationService.SendNotificationAsync(
                        receiverIds: new List<string> { transaction.AppUserId },
                        senderId: transaction.AppUserId,
                        title: "Analysis Ready! 📊",
                        body: "Your paid Passing analysis is completely done.",
                        type: NotificationType.AnalysisCompleted,
                        relatedEntityId: analysisId.ToString()
                    );
                }
                return player;
            }

            // (Dribbling) ---
            var dribbleRepo = _unitOfWork.GetRepository<DribblingDrillAnalysis>();
            var dribble = await dribbleRepo.GetByIdAsync(analysisId);
            if (dribble != null && !dribble.IsDeleted)
            {
                var aiResult = await CallAiApiAsync<DribblingApiResponseDto>("https://marwan001-driblling.hf.space/analyze",
                    new { video_url = dribble.OriginalVideoUrl });

                dribble.DrillDurationSeconds = aiResult.Kpis.DrillDurationSeconds;
                dribble.TotalTouches = aiResult.Kpis.TotalTouches;
                dribble.TouchesPerSecond = aiResult.Kpis.TouchesPerSecond;
                dribble.AvgPlayerSpeedKmh = aiResult.Kpis.AvgPlayerSpeedKmh;
                dribble.AvgBallDistanceMeters = aiResult.Kpis.AvgBallDistanceMeters;
                dribble.HeadUpPercentage = aiResult.Kpis.HeadUpPercentage;
                dribble.HipBounceVarianceMeters = aiResult.Kpis.HipBounceVarianceMeters;
                dribble.ConePassesForward = aiResult.Kpis.ConePassesForward;
                dribble.ConePassesBackward = aiResult.Kpis.ConePassesBackward;
                dribble.ConeHits = aiResult.Kpis.ConeHits;
                dribble.AnalyzedVideoUrl = aiResult.AnalyzedVideoUrl;
                dribble.IsPaid = true;

                dribbleRepo.Update(dribble);

                await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
                {
                    ActionType = ActivityAction.Dribbling,
                    EntityType = ActivityEntity.VideoAnalysis,
                    EntityId = analysisId.ToString(),
                    AppUserId = transaction.AppUserId,
                    AdditionalInfo = "Paid Analysis Executed via Transaction"
                });

                var isSaved = await _unitOfWork.CompleteAsync() > 0;
                if (isSaved)
                {
                    await _notificationService.SendNotificationAsync(
                        receiverIds: new List<string> { transaction.AppUserId },
                        senderId: transaction.AppUserId,
                        title: "Analysis Ready! 📊",
                        body: "Your paid Dribbling analysis is completely done.",
                        type: NotificationType.AnalysisCompleted,
                        relatedEntityId: analysisId.ToString()
                    );
                }
                return dribble;
            }

            // (Match) ---
            var matchRepo = _unitOfWork.GetRepository<MatchAnalysis>();
            var match = await matchRepo.GetByIdAsync(analysisId);
            if (match != null && !match.IsDeleted)
            {
                var aiResult = await CallAiApiAsync<MatchApiResponseDto>("https://marwan001-football-match.hf.space/analyze",
                    new { video_url = match.OriginalVideoUrl });

                match.Team1Possession = aiResult.Kpis.MatchSummary.Possession.GetValueOrDefault("Team_1");
                match.Team2Possession = aiResult.Kpis.MatchSummary.Possession.GetValueOrDefault("Team_2");
                match.Team1DistanceCoveredKm = aiResult.Kpis.MatchSummary.TeamPerformance.GetValueOrDefault("Team_1")?.DistanceCoveredKm ?? 0;
                match.Team1TopSpeedKmh = aiResult.Kpis.MatchSummary.TeamPerformance.GetValueOrDefault("Team_1")?.TopSpeedKmh ?? 0;
                match.Team2DistanceCoveredKm = aiResult.Kpis.MatchSummary.TeamPerformance.GetValueOrDefault("Team_2")?.DistanceCoveredKm ?? 0;
                match.Team2TopSpeedKmh = aiResult.Kpis.MatchSummary.TeamPerformance.GetValueOrDefault("Team_2")?.TopSpeedKmh ?? 0;
                match.TopSprintSpeed = aiResult.Kpis.MatchSummary.Highlights.TopSprintSpeed;
                match.TotalFrames = aiResult.Kpis.VideoInfo.TotalFrames;
                match.AnalyzedVideoUrl = aiResult.AnalyzedVideoUrl;
                match.IsPaid = true;

                matchRepo.Update(match);

                await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
                {
                    ActionType = ActivityAction.Match,
                    EntityType = ActivityEntity.VideoAnalysis,
                    EntityId = analysisId.ToString(),
                    AppUserId = transaction.AppUserId,
                    AdditionalInfo = "Paid Analysis Executed via Transaction"
                });

                var isSaved = await _unitOfWork.CompleteAsync() > 0;
                if (isSaved)
                {
                    await _notificationService.SendNotificationAsync(
                        receiverIds: new List<string> { transaction.AppUserId },
                        senderId: transaction.AppUserId,
                        title: "Analysis Ready! 📊",
                        body: "Your paid Match analysis is completely done.",
                        type: NotificationType.AnalysisCompleted,
                        relatedEntityId: analysisId.ToString()
                    );
                }
                return match;
            }

            throw new Exception("Analysis record not found in any table for the given transaction.");
        }

        private async Task<T> CallAiApiAsync<T>(string url, object payload)
        {
            var response = await _httpClient.PostAsJsonAsync(url, payload);
            if (!response.IsSuccessStatusCode) throw new Exception("AI API Communication Error.");
            return await response.Content.ReadFromJsonAsync<T>();
        }

        public async Task<object?> GetAnalysisDetailsAsync(Guid id, string userId)
        {
            object? result = null;

            result = await _unitOfWork.GetRepository<DrillAnalysis>().GetQueryable()
                .Where(a => a.Id == id && !a.IsDeleted)
                .Select(a => new
                {
                    a.Id,
                    Type = "Goalkeeper",
                    a.CreatedAt,
                    a.IsPaid,
                    a.OriginalVideoUrl,
                    a.AnalyzedVideoUrl,
                    a.KeeperHeightMeters,
                    KPIs = new { a.ReactionTimeSec, a.MaxExtensionMeters, a.MaxVelocityKmh, a.DeepestKneeAngleDeg },
                    Player = new { a.User.Name.FirstName, a.User.Name.SecondName, a.User.ProfilePicture },
                    Analyst = new
                    {
                        UserId = a.CreatedByUserId,
                        FullName = a.CreatedByUser.Name.FirstName + " " + a.CreatedByUser.Name.SecondName,
                        ProfilePicture = a.CreatedByUser.ProfilePicture
                    }
                }).FirstOrDefaultAsync();

            if (result == null)
            {
                result = await _unitOfWork.GetRepository<PlayerDrillAnalysis>().GetQueryable()
                .Where(a => a.Id == id && !a.IsDeleted)
                .Select(a => new
                {
                    a.Id,
                    Type = "Passing",
                    a.CreatedAt,
                    a.IsPaid,
                    a.OriginalVideoUrl,
                    a.AnalyzedVideoUrl,
                    KPIs = new { a.DrillDurationSeconds, a.TotalBallTouches, a.AvgBallSpeedKmh, a.AvgPlayerSpeedKmh, a.AvgRKneeAngleDeg },
                    Player = new { a.User.Name.FirstName, a.User.Name.SecondName, a.User.ProfilePicture },
                    Analyst = new
                    {
                        UserId = a.CreatedByUserId,
                        FullName = a.CreatedByUser.Name.FirstName + " " + a.CreatedByUser.Name.SecondName,
                        ProfilePicture = a.CreatedByUser.ProfilePicture
                    }
                }).FirstOrDefaultAsync();
            }

            if (result == null)
            {
                result = await _unitOfWork.GetRepository<DribblingDrillAnalysis>().GetQueryable()
               .Where(a => a.Id == id && !a.IsDeleted)
               .Select(a => new
               {
                   a.Id,
                   Type = "Dribbling",
                   a.CreatedAt,
                   a.IsPaid,
                   a.OriginalVideoUrl,
                   a.AnalyzedVideoUrl,
                   KPIs = new { a.DrillDurationSeconds, a.TotalTouches, a.TouchesPerSecond, a.AvgPlayerSpeedKmh, a.AvgBallDistanceMeters, a.HeadUpPercentage, a.HipBounceVarianceMeters, a.ConePassesForward, a.ConePassesBackward, a.ConeHits },
                   Player = new { a.User.Name.FirstName, a.User.Name.SecondName, a.User.ProfilePicture },
                   Analyst = new
                   {
                       UserId = a.CreatedByUserId,
                       FullName = a.CreatedByUser.Name.FirstName + " " + a.CreatedByUser.Name.SecondName,
                       ProfilePicture = a.CreatedByUser.ProfilePicture
                   }
               }).FirstOrDefaultAsync();
            }

            if (result == null)
            {
                result = await _unitOfWork.GetRepository<MatchAnalysis>().GetQueryable()
               .Where(a => a.Id == id && !a.IsDeleted)
               .Select(a => new
               {
                   a.Id,
                   Type = "Match",
                   a.CreatedAt,
                   a.IsPaid,
                   a.OriginalVideoUrl,
                   a.AnalyzedVideoUrl,
                   KPIs = new { a.Team1Possession, a.Team2Possession, a.Team1DistanceCoveredKm, a.Team1TopSpeedKmh, a.Team2DistanceCoveredKm, a.Team2TopSpeedKmh, a.TopSprintSpeed, a.TotalFrames },
                   Player = new { a.User.Name.FirstName, a.User.Name.SecondName, a.User.ProfilePicture },
                   Analyst = new
                   {
                       UserId = a.CreatedByUserId,
                       FullName = a.CreatedByUser.Name.FirstName + " " + a.CreatedByUser.Name.SecondName,
                       ProfilePicture = a.CreatedByUser.ProfilePicture
                   }
               }).FirstOrDefaultAsync();
            }


            if (result != null)
            {
                await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
                {
                    ActionType = ActivityAction.View,
                    EntityType = ActivityEntity.VideoAnalysis,
                    EntityId = id.ToString(),
                    AppUserId = userId,
                    Timestamp = DateTime.UtcNow,
                    AdditionalInfo = "Analysis Report Viewed"
                });
                await _unitOfWork.CompleteAsync();
            }

            return result;
        }

        public async Task<AuthResponseDto> DeleteAnalysisAsync(Guid id, string userId)
        {
            var now = DateTime.UtcNow;
            int affected = 0;

            affected = await _unitOfWork.GetRepository<DrillAnalysis>().GetQueryable()
                .Where(a => a.Id == id && a.CreatedByUserId == userId && !a.IsDeleted)
                .ExecuteUpdateAsync(s => s.SetProperty(a => a.IsDeleted, true).SetProperty(a => a.DeletedAt, now));

            if (affected == 0)
                affected = await _unitOfWork.GetRepository<PlayerDrillAnalysis>().GetQueryable()
                    .Where(a => a.Id == id && a.CreatedByUserId == userId && !a.IsDeleted)
                    .ExecuteUpdateAsync(s => s.SetProperty(a => a.IsDeleted, true).SetProperty(a => a.DeletedAt, now));

            if (affected == 0)
                affected = await _unitOfWork.GetRepository<DribblingDrillAnalysis>().GetQueryable()
                    .Where(a => a.Id == id && a.CreatedByUserId == userId && !a.IsDeleted)
                    .ExecuteUpdateAsync(s => s.SetProperty(a => a.IsDeleted, true).SetProperty(a => a.DeletedAt, now));

            if (affected == 0)
                affected = await _unitOfWork.GetRepository<MatchAnalysis>().GetQueryable()
                    .Where(a => a.Id == id && a.CreatedByUserId == userId && !a.IsDeleted)
                    .ExecuteUpdateAsync(s => s.SetProperty(a => a.IsDeleted, true).SetProperty(a => a.DeletedAt, now));

            if (affected > 0)
            {
                await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
                {
                    ActionType = ActivityAction.Delete,
                    EntityType = ActivityEntity.VideoAnalysis,
                    EntityId = id.ToString(),
                    AppUserId = userId,
                    Timestamp = now,
                    AdditionalInfo = "Analysis soft-deleted by user"
                });
                await _unitOfWork.CompleteAsync();

                await _notificationService.DeleteRelatedNotificationsAsync(
            relatedEntityId: id.ToString(),
            type: NotificationType.AnalysisCompleted,
            senderId: userId); 
                return AuthResponseDto.Success("Analysis deleted successfully.");
            }

            return AuthResponseDto.Failure("Analysis not found or unauthorized.");
        }


    }
}
