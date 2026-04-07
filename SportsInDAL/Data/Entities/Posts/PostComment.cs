namespace SportsInDAL.Data.Entities.Posts
{
    public class PostComment : BaseEntity
    {
        public string Text { get; set; } = null!;
        public Guid PostId { get; set; }
        public virtual Post Post { get; set; } = null!;

    }
}
