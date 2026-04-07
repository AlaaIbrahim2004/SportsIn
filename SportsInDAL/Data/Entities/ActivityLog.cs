using SportsInDAL.Data.Entities.Enums;

namespace SportsInDAL.Data.Entities
{
    public class ActivityLog
    {
        public Guid Id { get; set; }
        public ActivityAction ActionType { get; set; }
        public ActivityEntity EntityType { get; set; }

        // Entity that action done on it like comment
        public string? EntityId { get; set; }
        // Entity that Entityaction done on it like post
        public string? ParentEntityId { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        // For flexible info like search terms or specific metadata
        public string? AdditionalInfo { get; set; }


        public string AppUserId { get; set; } = null!;
        public virtual AppUser AppUser { get; set; } = null!;
    }
}
