namespace SportsInDAL.Data.Entities.Posts
{
    public class UserPostProgress : BaseEntity
    {
        public Guid PostId { get; set; }
        public virtual Post Post { get; set; } = null!;

        public double WatchedTime { get; set; }
        public bool IsWatched { get; set; }
        public DateTime LastWatchedAt { get; set; } = DateTime.UtcNow;
        public double VideoZoomScale { get; set; } = 1.0;
    }
}
