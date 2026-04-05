namespace SportsInDAL.Data.Entities.Advertisements
{
    public class AdLike : BaseEntity
    {
        public Guid AdvertisementId { get; set; }
        public virtual Advertisement Advertisement { get; set; } = null!;
    }
}
