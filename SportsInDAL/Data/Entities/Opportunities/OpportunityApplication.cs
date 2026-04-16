using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInDAL.Data.Entities.Opportunities
{
    public class OpportunityApplication
    {
        // Guid used as Primary Key to avoid Identity property limitations in SQL Server
        public Guid Id { get; set; } = Guid.NewGuid();

        // Foreign Key for the Opportunity
        public Guid OpportunityId { get; set; }
        public virtual Opportunity Opportunity { get; set; } = null!;

        // Foreign Key for the Applicant (AppUser)
        public string ApplicantId { get; set; } = null!;
        public virtual AppUser Applicant { get; set; } = null!;

        // Timestamp of when the application was submitted
        public DateTime AppliedDate { get; set; } = DateTime.UtcNow;

        // Current status of the application: "Pending", "Accepted", "Rejected"
        public string Status { get; set; } = "Pending";

        // Soft delete flag to maintain data integrity without physical deletion
        public bool IsDeleted { get; set; } = false;
    }
}
