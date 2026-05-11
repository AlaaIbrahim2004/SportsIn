using Microsoft.EntityFrameworkCore;
using SportsInDAL.Data.Entities.Enums;
using System;

namespace SportsInDAL.Data.Entities.Opportunities
{
    /// <summary>
    /// Opportunity Entity - Optimized for high performance search.
    /// GUID is used as a unique identifier for mobile detail requests.
    /// </summary>
    public class Opportunity
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string? AdditionalNotes { get; set; }
        public string? Location { get; set; }
        public string? MediaUrl { get; set; }

        // Strategic Metadata
        public DateTime CreatedAt { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }

        // Relationships
        public string PublisherId { get; set; } = null!;
        public virtual AppUser Publisher { get; set; } = null!;

        public int SportTypeId { get; set; }
        public virtual SportTypeEntity SportType { get; set; } = null!;

        // 🌟 THE ARCHITECTURAL MAGIC: separating AI criteria into its own complex object 🌟
        public virtual OpportunityMatchCriteria MatchCriteria { get; set; } = new OpportunityMatchCriteria();

        public virtual ICollection<OpportunityApplication> Applications { get; set; } = new HashSet<OpportunityApplication>();

        #region Recommendation
        public string? GorseLabels { get; set; }
        #endregion
    }


    [Owned]
    public class OpportunityMatchCriteria
    {
        // --- General Requirements ---
        // Null means "Any" or "Not Specified" for the AI
        public string? TargetUserType { get; set; } // e.g., "Player", "Coach", "Scout"
        public Gender? TargetGender { get; set; }
        public int? MinAge { get; set; }
        public int? MaxAge { get; set; }
        public string? TargetLocation { get; set; }

        // --- Player Specific Requirements ---
        public string? TargetPosition { get; set; } // e.g., "GK", "ST", "CB"
        public double? MinHeight { get; set; }      // In cm
        public double? MaxHeight { get; set; }      // In cm
        public double? MinWeight { get; set; }      // In kg
        public double? MaxWeight { get; set; }      // In kg
        public string? PreferredClubExperience { get; set; }

        // --- Coach/Scout Specific Requirements ---
        public string? TargetSpecialization { get; set; } // e.g., "Fitness Coach", "Talent Scout"
        public int? MinExperienceYears { get; set; }
        public string? RequiredCertifications { get; set; } // e.g., "CAF A, UEFA B"
    }
}