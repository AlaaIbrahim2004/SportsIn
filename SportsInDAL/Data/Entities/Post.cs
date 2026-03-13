namespace SportsInDAL.Data.Entities
{
    public class Post : BaseEntity
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string? MediaUrl { get; set; } // Cloudinary
        public bool IsActive { get; set; }


        public virtual ICollection<PostLike> Likes { get; set; } = new HashSet<PostLike>();
        public virtual ICollection<PostComment> Comments { get; set; } = new HashSet<PostComment>();


        public int SportTypeId { get; set; }
        public virtual SportTypeEntity SportType { get; set; } = null!;

        #region Recommendation
        public string? GorseLabels { get; set; }
        #endregion
    }
}
