using SportsInDAL.Data.Entities.Enums;

namespace SportsInDAL.Data.Entities
{
    public class Post : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? MediaUrl { get; set; } // Cloudinary
        public SportType SportType { get; set; } // Added here for better filtering

        public string AppUserId { get; set; }
        public virtual AppUser AppUser { get; set; } = null!;

        public virtual ICollection<PostLike> Likes { get; set; } = new HashSet<PostLike>();
        public virtual ICollection<PostComment> Comments { get; set; } = new HashSet<PostComment>();
    }
}
