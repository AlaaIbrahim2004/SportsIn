using SportsInDAL.Data.Entities;
using System;

namespace SportsInDAL.Data.Entities
{
    /// <summary>
    /// Pure Entity for Opportunity Application.
    /// All constraints and relationships are managed via Fluent API in the Configuration file.
    /// </summary>
    public class OpportunityApplication
    {
        public Guid Id { get; set; }

        // Foreign Key to Opportunity
        public Guid OpportunityId { get; set; }
        public virtual Opportunity Opportunity { get; set; } = null!;

        // Foreign Key to the User applying (Player/Coach/Scout)
        public string ApplicantId { get; set; } = null!;
        public virtual AppUser Applicant { get; set; } = null!;

        public DateTime AppliedDate { get; set; }

        // Status of the application (e.g., Pending, Accepted, Rejected)
        public string Status { get; set; } = null!;

        public bool IsDeleted { get; set; }

    }
}