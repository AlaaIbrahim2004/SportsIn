using SportsInDAL.Data.Entities;

namespace SportsInBLL.Interfaces
{
    public interface IVideoAnalysisService
    {
        Task<DrillAnalysis> AnalyzeAndSaveAsync(string videoUrl, double keeperHeight, string userId);
        Task<PlayerDrillAnalysis> AnalyzePlayerAndSaveAsync(string videoUrl, string userId);
        Task<DribblingDrillAnalysis> AnalyzeDribblingAndSaveAsync(string videoUrl, string userId);
    }
}
