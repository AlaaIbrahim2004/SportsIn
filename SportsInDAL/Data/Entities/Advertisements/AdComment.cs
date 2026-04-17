namespace SportsInDAL.Data.Entities.Advertisements
{
    public class AdComment : BaseEntity
    {
        public string Text { get; set; } = null!;
        public Guid AdvertisementId { get; set; }
        public virtual Advertisement Advertisement { get; set; } = null!;
    }
}
