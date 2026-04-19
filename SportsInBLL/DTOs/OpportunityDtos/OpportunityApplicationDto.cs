using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.DTOs.OpportunityDtos
{
    public class OpportunityApplicationDto

    {// Unique ID for the application record itself (The junction table ID)
        public Guid ApplicationId { get; set; }

        // The User ID of the person who applied
        public string ApplicantId { get; set; } = null!;

        public string ApplicantName { get; set; } = null!;

        public string? ProfilePictureUrl { get; set; }

        // Displays the role dynamically: "Player", "Coach", or "Scout"
        public string ApplicantType { get; set; } = null!;

        // Current status: "Pending", "Accepted", "Rejected"
        public string Status { get; set; } = null!;

        public string Gender { get; set; }=null!;
        public string City { get; set; } = null!;

        //This list will contain the specific chips (Position, Age, Exp, etc.)
        public List<string> MatchInsights { get; set; } = new List<string>();

    }
}
