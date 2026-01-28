namespace SportsInDAL.Data.Entities
{
    public class PostComment : BaseEntity
    {
        public string Text { get; set; } = string.Empty;

        public int PostId { get; set; }
        public virtual Post Post { get; set; } = null!;

        public string AppUserId { get; set; }
        public virtual AppUser AppUser { get; set; } = null!;
    }
}
