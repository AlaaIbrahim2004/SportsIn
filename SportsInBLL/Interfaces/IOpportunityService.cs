using SportsInBLL.DTOs.OpportunityDtos;
using SportsInBLL.DTOs.Shared;

namespace SportsInBLL.Interfaces
{
    /// <summary>
    /// Contract for Opportunity Business Logic Operations.
    /// </summary>
    public interface IOpportunityService
    {
        /// <summary>
        /// Retrieves a paginated list of summarized opportunities based on search and filter criteria.
        /// </summary>
        Task<PagedResultDto<OpportunityReadDto>> GetAllOpportunitiesAsync(string? searchTerm, int? sportTypeId, int pageNumber, int pageSize, string userId);
        Task<bool> ApplyForOpportunityAsync(Guid opportunityId, string userId);
        Task<PagedResultDto<OpportunityApplicationDto>> GetOpportunityApplicantsAsync(Guid opportunityId, string? status, int pageNumber, int pageSize,string currentUserId);
        Task<bool> UpdateApplicationStatusAsync(Guid applicationId, string status, string currentUserId);
        Task<bool> ToggleOpportunityActiveStatusAsync(Guid opportunityId, string currentUserId);
        Task<OpportunityDetailsFormDto?> GetOpportunityForEditAsync(Guid id,string userId);
        Task<bool> UpdateOpportunityAsync(Guid id, OpportunityDetailsFormDto model, string currentUserId);
        Task<bool> CreateOpportunityAsync(OpportunityDetailsFormDto model, string currentUserId);
        Task<bool> DeleteOpportunityAsync(Guid opportunityId, string currentUserId);
        Task<PagedResultDto<OpportunityReadDto>> GetTargetOpportunitiesAsync(string targetId, int pageNumber, int pageSize);
        Task<PagedResultDto<OpportunityReadDto>> GetPublisherActiveOpportunitiesAsync(string userId, int pageNumber, int pageSize);
        Task<PagedResultDto<OpportunityReadDto>> GetPublisherInactiveOpportunitiesAsync(string userId, int pageNumber, int pageSize);
        Task<PagedResultDto<OpportunityApplicationDto>> GetRecommendedCandidatesAsync(Guid opportunityId, string currentUserId, int pageNumber = 1,int pageSize = 10);
    }
    /// <summary>
    /// Retrieves full detailed information for a specific opportunity.
    /// </summary>
    //Task<OpportunityDetailDto?> GetOpportunityByIdAsync(int id);
}
