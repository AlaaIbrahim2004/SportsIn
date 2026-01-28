using SportsInDAL.Data.Entities.Enums;

namespace SportsInDAL.Data.Entities
{
    public class ActivityLog
    {
        public int Id { get; set; }
        public string AppUserId { get; set; }

        public ActivityAction ActionType { get; set; } // Like, View, Search, etc.
        public ActivityEntity EntityType { get; set; } // Post, Opportunity, etc.

        // Entity that action done on it like comment
        public int EntityId { get; set; }
        // Entity that Entityaction done on it like post
        public int ParentEntityId { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;


        // For flexible info like search terms or specific metadata
        public string? AdditionalInfo { get; set; }
    }
}
