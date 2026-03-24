using SportsInDAL.Data.Entities;

namespace SportsInBLL.Interfaces
{
    public interface IVideoAnalysisService
    {
        Task<DrillAnalysis> AnalyzeAndSaveAsync(string videoUrl, double keeperHeight);
    }
}
