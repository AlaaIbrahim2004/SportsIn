namespace SportsInDAL.Data.Entities.Posts
{
    public class PostLike : BaseEntity
    {
        public Guid PostId { get; set; }
        public virtual Post Post { get; set; } = null!;

    }
}
