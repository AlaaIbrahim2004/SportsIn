using Microsoft.EntityFrameworkCore;
using SportsInBLL.DTOs;
using SportsInBLL.DTOs.OpportunityDtos;
using SportsInBLL.Interfaces;
using SportsInDAL.Data.Entities;
using SportsInDAL.Repositories;
using SportsInDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SportsInBLL.Services
{
    /// <summary>
    /// Service for managing sports opportunities with high-performance search and pagination.
    /// </summary>
    public class OpportunityService : IOpportunityService
    {
        private readonly IUnitOfWork _unitOfWork;

        public OpportunityService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Gets a paginated list of opportunities for the main feed.
        /// Returning OpportunityReadDto (Lightweight version).
        /// </summary>
        public async Task<PagedResultDto<OpportunityReadDto>> GetAllOpportunitiesAsync(string? searchTerm, int? sportTypeId, int pageNumber, int pageSize)
        {
            try
            {
                var query = _unitOfWork.GetRepository<Opportunity>().GetQueryable()
                    .AsNoTracking()
                    //.Include(o => o.Publisher)
                    .Where(o => o.IsActive && o.EndDate > DateTime.UtcNow);

                // Search by Title
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    searchTerm = searchTerm.Trim().ToLower();
                    query = query.Where(o => o.Title.ToLower().Contains(searchTerm));
                }

                // Filter by Sport if provided
                if (sportTypeId.HasValue && sportTypeId > 0)
                {
                    query = query.Where(o => o.SportTypeId == sportTypeId);
                }

                var totalCount = await query.CountAsync();

                var items = await query
                    .OrderByDescending(o => o.CreatedAt)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(o => new OpportunityReadDto
                    {
                        Id = o.Id,
                        Title = o.Title,
                        PublisherName = o.Publisher.Name.FirstName,
                        MediaUrl = o.MediaUrl
                    })
                    .ToListAsync();

                return new PagedResultDto<OpportunityReadDto>
                {
                    Items = items,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
            catch (Exception)
            {
                return new PagedResultDto<OpportunityReadDto> { PageNumber = pageNumber, PageSize = pageSize };
            }
        }

        public async Task<bool> ToggleOpportunityActiveStatusAsync(Guid opportunityId, string currentUserId)
        {
            try
            {
                var opportunity = await _unitOfWork.GetRepository<Opportunity>().GetQueryable()
                    .FirstOrDefaultAsync(o => o.Id == opportunityId);

                if (opportunity == null || opportunity.PublisherId != currentUserId)
                    return false;
                opportunity.IsActive = !opportunity.IsActive;

                // Validation: Cannot activate an already expired opportunity
                if (!opportunity.IsActive && opportunity.EndDate < DateTime.UtcNow) return false;

                _unitOfWork.GetRepository<Opportunity>().Update(opportunity);
                return await _unitOfWork.CompleteAsync() > 0;
            }
            catch { return false; }
        }



        public async Task<OpportunityDetailsFormDto?> GetOpportunityForEditAsync(Guid id)
        {
            try
            {
                // We project directly to the DTO. EF handles the Join for SportType automatically.
                return await _unitOfWork.GetRepository<Opportunity>().GetQueryable()
                    .AsNoTracking()
                    .Where(o => o.Id == id)
                    .Select(o => new OpportunityDetailsFormDto
                    {
                        Title = o.Title,
                        Description = o.Description,
                        Requirements = o.Requirements!,
                        EndDate = o.EndDate,
                        SportTypeId = o.SportTypeId,
                        MediaUrl = o.MediaUrl
                    }).FirstOrDefaultAsync();
            }
            catch
            {
                return null;
            }
        }

        #region Application & Management Methods (The logic you missed)

        public async Task<bool> ApplyForOpportunityAsync(Guid opportunityId, string userId)
        {
            try
            {
                // 1. Fetch the opportunity to validate its state
                var opportunity = await _unitOfWork.GetRepository<Opportunity>().GetQueryable()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(o => o.Id == opportunityId);

                // 2. Validation Rules
                if (opportunity == null) return false; // Opportunity doesn't exist
                if (!opportunity.IsActive || opportunity.EndDate < DateTime.UtcNow) return false; // Expired or Inactive
                if (opportunity.PublisherId == userId) return false; // Publisher cannot apply to their own opportunity

                // 3. Check for duplicate application
                var alreadyApplied = await _unitOfWork.GetRepository<OpportunityApplication>().GetQueryable()
                    .AnyAsync(a => a.OpportunityId == opportunityId && a.ApplicantId == userId);

                if (alreadyApplied) return false;

                // 4. Create and Save
                var application = new OpportunityApplication
                {
                    OpportunityId = opportunityId,
                    ApplicantId = userId,
                    Status = "Pending",
                    AppliedDate = DateTime.UtcNow
                };

                await _unitOfWork.GetRepository<OpportunityApplication>().AddAsync(application);

                // CompleteAsync will hit the database
                return await _unitOfWork.CompleteAsync() > 0;
            }
            catch (Exception ex)
            {
                // Log the error (ex) here if you have a logger
                return false;
            }
        }

        public async Task<PagedResultDto<OpportunityApplicationDto>> GetOpportunityApplicantsAsync(Guid opportunityId, string? status, int pageNumber, int pageSize)
        {
            try
            {
                var query = _unitOfWork.GetRepository<OpportunityApplication>().GetQueryable()
                    .AsNoTracking()
                    .Where(ap => ap.OpportunityId == opportunityId);

                // Filter by status (Accepted, Rejected, Pending) for the Figma tabs
                if (!string.IsNullOrWhiteSpace(status))
                    query = query.Where(ap => ap.Status == status);

                var totalCount = await query.CountAsync();

                var items = await query
                    .OrderByDescending(ap => ap.AppliedDate)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(ap => new OpportunityApplicationDto
                    {
                        ApplicationId = ap.Id,
                        ApplicantId = ap.ApplicantId,
                        ApplicantName = ap.Applicant.Name.FirstName + " " + ap.Applicant.Name.SecondName,
                        ProfilePictureUrl = ap.Applicant.ProfilePicture,
                        Status = ap.Status,
                        // Determine User Type dynamically
                        ApplicantType = ap.Applicant.PlayerProfile != null ? "Player" :
                                        ap.Applicant.CoachProfile != null ? "Coach" :
                                        ap.Applicant.InstituteProfile != null ? "Institute" :
                                        ap.Applicant.ScoutProfile != null ? "Scout" : "User"
                    })
                    .ToListAsync();
                return new PagedResultDto<OpportunityApplicationDto>
                {
                    Items = items,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };

            }
            catch (Exception)
            {
                return new PagedResultDto<OpportunityApplicationDto> { PageNumber = pageNumber, PageSize = pageSize };

            }
        }



        public async Task<bool> UpdateApplicationStatusAsync(int applicationId, string status, string currentUserId)
        {
            try
            {
                var validStatuses = new[] { "Accepted", "Rejected", "Pending" };
                var matchedStatus = validStatuses.FirstOrDefault(s => s.Equals(status, StringComparison.OrdinalIgnoreCase));

                // 2. Fetch application with its Opportunity to verify ownership
                var application = await _unitOfWork.GetRepository<OpportunityApplication>().GetQueryable()
                    .Include(ap => ap.Opportunity)
                    .FirstOrDefaultAsync(ap => ap.Id == applicationId);

                if (application == null) return false;

                // 3. Security Check: Only the opportunity publisher can perform this action
                if (application.Opportunity.PublisherId != currentUserId) return false;

                // 4. Performance Check: If the status is the same, no need to update
                if (application.Status == status) return true;

                // 5. Apply the change
                application.Status = status;
                _unitOfWork.GetRepository<OpportunityApplication>().Update(application);

                return await _unitOfWork.CompleteAsync() > 0;
            }
            catch (Exception)
            {
                // In a real app, log the exception here
                return false;
            }
        }

        public async Task<bool> UpdateOpportunityAsync(Guid id, OpportunityDetailsFormDto model, string currentUserId)
        {
            try
            {
                // 1. CK_Opportunity_Title_NotEmpty: Ensure title is not just whitespace
                if (string.IsNullOrWhiteSpace(model.Title))
                    return false;

                // 2. CK_Opportunity_SportTypeId_Positive: Ensure valid positive ID
                if (model.SportTypeId <= 0)
                    return false;

                if (model.EndDate <= DateTime.UtcNow)
                    return false;
                var opportunity = await _unitOfWork.GetRepository<Opportunity>().GetQueryable()
                    .FirstOrDefaultAsync(o => o.Id == id);

                if (opportunity == null || opportunity.PublisherId != currentUserId)
                    return false;
                // Extra Validation: EndDate must be after the original record's CreatedAt
                if (model.EndDate <= opportunity.CreatedAt)
                    return false;

                opportunity.Title = model.Title;
                opportunity.Description = model.Description;
                opportunity.Requirements = model.Requirements;
                opportunity.EndDate = model.EndDate;
                opportunity.SportTypeId = model.SportTypeId;
                opportunity.MediaUrl = model.MediaUrl;

                _unitOfWork.GetRepository<Opportunity>().Update(opportunity);
                return await _unitOfWork.CompleteAsync() > 0;
            }
            catch
            {
                return false;
            }
        }
        public async Task<bool> CreateOpportunityAsync(OpportunityDetailsFormDto model, string currentUserId)
        {
            try
            {
                // --- Business Rules (Sync with Database Check Constraints) ---

                // 1. CK_Opportunity_Title_NotEmpty
                if (string.IsNullOrWhiteSpace(model.Title))
                    return false;

                // 2. CK_Opportunity_SportTypeId_Positive
                if (model.SportTypeId <= 0)
                    return false;

                // 3. CK_Opportunity_EndDate_After_CreatedAt
                // New opportunities must have an end date in the future
                if (model.EndDate <= DateTime.UtcNow)
                    return false;

                // Mapping DTO to Entity
                var opportunity = new Opportunity
                {
                    Id = Guid.NewGuid(),
                    Title = model.Title.Trim(),
                    Description = model.Description,
                    Requirements = model.Requirements,
                    EndDate = model.EndDate,
                    SportTypeId = model.SportTypeId,
                    MediaUrl = model.MediaUrl,
                    PublisherId = currentUserId,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true // Active by default on creation
                };

                await _unitOfWork.GetRepository<Opportunity>().AddAsync(opportunity);
                return await _unitOfWork.CompleteAsync() > 0;
            }
            catch
            {
                return false;
            }
        }

        #endregion



    }
}