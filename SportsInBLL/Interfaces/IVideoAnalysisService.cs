using SportsInBLL.DTOs;
using SportsInBLL.DTOs.Shared;
using SportsInBLL.DTOs.Video_Analysis;
using SportsInDAL.Data.Entities.VideoAnalysis;

namespace SportsInBLL.Interfaces
{
    public interface IVideoAnalysisService
    {
        Task<DrillAnalysis> AnalyzeAndSaveAsync(string videoUrl, double keeperHeight, string analystId, string targetUserId);
        Task<PlayerDrillAnalysis> AnalyzePlayerAndSaveAsync(string videoUrl, string analystId, string targetUserId);
        Task<DribblingDrillAnalysis> AnalyzeDribblingAndSaveAsync(string videoUrl, string analystId, string targetUserId);
        Task<MatchAnalysis> AnalyzeMatchAndSaveAsync(string videoUrl, string analystId, string targetUserId);
        Task<PagedResultDto<UserSummaryDto>> GetMyAnalyzedUsersPagedAsync(string analystId, int pageNumber = 1, int pageSize = 10);
        Task<PagedResultDto<AnalysisSummaryDto>> GetAnalysesForTargetPagedAsync(string analystId, string targetUserId, bool? isPaid = null, int pageNumber = 1, int pageSize = 10);
        Task<PagedResultDto<AnalysisSummaryDto>> GetSelfAnalysesPagedAsync(string userId, int pageNumber = 1, int pageSize = 10);
        Task<PagedResultDto<AnalysisSummaryDto>> GetMyLibrarySearchPagedAsync(string analystId, string? searchTerm, string? drillType, int page = 1, int size = 10);
        Task<PagedResultDto<AnalysisSummaryDto>> GetPublicTalentsSearchPagedAsync(string? userId, string? searchTerm, string? drillType, int page = 1, int size = 10);
        Task<object> ExecuteAnalysisByTransactionAsync(string gatewayTransactionId);
        Task<object?> GetAnalysisDetailsAsync(Guid id, string userId);
        Task<AuthResponseDto> DeleteAnalysisAsync(Guid id, string userId);
    }
}
