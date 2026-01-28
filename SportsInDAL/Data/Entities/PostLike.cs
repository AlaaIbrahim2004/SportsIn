namespace SportsInDAL.Data.Entities
{
    public class PostLike : BaseEntity
    {
        public int PostId { get; set; }
        public virtual Post Post { get; set; } = null!;

        public string AppUserId { get; set; }
        public virtual AppUser AppUser { get; set; } = null!;
    }
}
