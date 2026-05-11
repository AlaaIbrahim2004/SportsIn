using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using SportsInBLL.DTOs;
using SportsInBLL.DTOs.OpportunityDtos;
using SportsInBLL.Interfaces;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SportsInPL.Controllers
{
    /// <summary>
    /// Controller for managing sports opportunities and applications.
    /// Secured with JWT Authentication and Role-based access control.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Default policy: Authentication required for all endpoints
    public class OpportunityController : ControllerBase
    {
        private readonly IOpportunityService _opportunityService;

        public OpportunityController(IOpportunityService opportunityService)
        {
            _opportunityService = opportunityService;
        }

        #region Public Feed & Discovery

        /// <summary>
        /// Retrieves the public opportunities feed.
        /// Supports filtering by search term and sport type.
        /// Accessible without login (Optional).
        /// </summary>
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetFeed(
            [FromQuery] string? searchTerm,
            [FromQuery] int? sportTypeId,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _opportunityService.GetAllOpportunitiesAsync(searchTerm, sportTypeId, pageNumber, pageSize, userId!);
            return Ok(result);
        }

        /// <summary>
        /// Fetches full details for a specific opportunity.
        /// Used for both viewing details and populating the edit form.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDetails(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _opportunityService.GetOpportunityForEditAsync(id,userId!);
            if (result == null)
                return NotFound(new { Message = "Opportunity not found" });

            return Ok(result);
        }

        #endregion

        #region Publisher Management (Clubs, Coaches, Institutes)

        /// <summary>
        /// Creates a new sports opportunity.
        /// Limited to verified organizations and coaches.
        /// </summary>
        [Authorize(Roles = "Club,Coach,Institute,Scout")]
        [HttpPost]
        [RequestSizeLimit(100_000_000)]
        public async Task<IActionResult> Create([FromForm] OpportunityDetailsFormDto model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _opportunityService.CreateOpportunityAsync(model, userId!);

            if (result)
                return Ok(new { Message = "Opportunity published successfully" });

            return BadRequest(new { Message = "Creation failed. Please verify your data and expiration date." });
        }

        /// <summary>
        /// Updates an existing opportunity.
        /// Only the original publisher can modify the record.
        /// </summary>
        [Authorize(Roles = "Club,Coach,Institute,Scout")]
        [HttpPut("{id}")]
        [RequestSizeLimit(100_000_000)]
        public async Task<IActionResult> Update(Guid id, [FromForm] OpportunityDetailsFormDto model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _opportunityService.UpdateOpportunityAsync(id, model, userId!);

            if (result)
                return Ok(new { Message = "Opportunity updated successfully" });

            return BadRequest(new { Message = "Update failed. You may not be the owner or the data is invalid." });
        }

        /// <summary>
        /// Toggles the visibility (IsActive) of an opportunity.
        /// Useful for closing/reopening applications without deletion.
        /// </summary>
        [Authorize(Roles = "Club,Coach,Institute,Scout")]
        [HttpPatch("{id}/toggle")]
        public async Task<IActionResult> ToggleVisibility(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _opportunityService.ToggleOpportunityActiveStatusAsync(id, userId!);

            if (result)
                return Ok(new { Message = "Visibility status updated successfully" });

            return BadRequest(new { Message = "Failed to toggle visibility. Check if the opportunity has expired." });
        }


        /// <summary>
        /// Deletes an opportunity(Soft Delete).
        /// Removes the record from the public feed but preserves it in the DB.
        /// </summary>
        [Authorize(Roles = "Club,Coach,Institute,Scout")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _opportunityService.DeleteOpportunityAsync(id, userId!);

            if (result)
                return Ok(new { Message = "Opportunity deleted successfully" });

            return BadRequest(new { Message = "Delete operation failed." });
        }

        #endregion

        #region Application Processing

        /// <summary>
        /// Submits an application for a specific opportunity.
        /// Restricted to users who are not the publisher of the opportunity.
        /// </summary>
        [HttpPost("{id}/apply")]
        public async Task<IActionResult> Apply(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _opportunityService.ApplyForOpportunityAsync(id, userId!);

            if (result)
                return Ok(new { Message = "Application submitted successfully" });

            return BadRequest(new { Message = "Application failed. You might have already applied or the opportunity is closed." });
        }

        /// <summary>
        /// Lists all applicants for a specific opportunity.
        /// Can be filtered by status (All, Pending, Accepted, Rejected).
        /// </summary>
        [HttpGet("{id}/applicants")]
        [Authorize(Roles = "Club,Coach,Institute,Scout")]
        public async Task<IActionResult> GetApplicants(
            Guid id,
            [FromQuery] string? status,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            // Identity check is handled within the service for extra security
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _opportunityService.GetOpportunityApplicantsAsync(id, status, pageNumber, pageSize, userId!);
            return Ok(result);
        }

        [Authorize()]
        [HttpGet("my-active")]
        public async Task<IActionResult> GetMyActiveOpportunities([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _opportunityService.GetPublisherActiveOpportunitiesAsync(userId!, page, pageSize);
            return Ok(result);
        }

        [Authorize()]
        [HttpGet("my-inactive")]
        public async Task<IActionResult> GetMyInactiveOpportunities([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _opportunityService.GetPublisherInactiveOpportunitiesAsync(userId!, page, pageSize);
            return Ok(result);
        }

        [Authorize()]
        [HttpGet("{targetUserId}/Target")]
        public async Task<IActionResult> GetTargetOpportunities(string targetUserId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _opportunityService.GetTargetOpportunitiesAsync(targetUserId, page, pageSize);
            return Ok(result);
        }

        /// <summary>
        /// Updates the status of an application.
        /// Accepts "Accepted" or "Rejected" as status values.
        /// </summary>
        [HttpPatch("applications/{applicationId}/status")]
        [Authorize(Roles = "Club,Coach,Institute,Scout")]
        public async Task<IActionResult> ProcessApplication(Guid applicationId, [FromQuery] string status)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _opportunityService.UpdateApplicationStatusAsync(applicationId, status, userId!);

            if (result)
                return Ok(new { Message = $"Applicant marked as {status}" });

            return BadRequest(new { Message = "Failed to update application status." });
        }

        #endregion

        /// <summary>
        /// GET: api/opportunities/{id}/recommendations
        /// Fetches AI-powered candidate recommendations for a specific opportunity.
        /// </summary>
        [HttpGet("{id}/recommendations")]
        public async Task<IActionResult> GetAIRecommendations(Guid id, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            // 1. Validation: Ensure the ID is valid
            if (id == Guid.Empty)
            {
                return BadRequest("Invalid Opportunity ID.");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            // 2. Call the service logic we built (Gorse AI + SQL Filtering)
            var result = await _opportunityService.GetRecommendedCandidatesAsync(id, userId!, pageNumber, pageSize);

            // 3. Return the paginated result to the mobile app
            if (result == null || !result.Items.Any())
            {
                return NotFound("No matching candidates found for this opportunity yet.");
            }

            return Ok(result);
        }
    }
}