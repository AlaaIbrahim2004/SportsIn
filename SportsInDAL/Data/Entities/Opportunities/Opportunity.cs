using System;

namespace SportsInDAL.Data.Entities.Opportunities
namespace SportsInDAL.Data.Entities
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
        public string? Requirements { get; set; }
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
        #region Recommendation
        public string? GorseLabels { get; set; }
        #endregion
    }
}