using SportsInDAL.Data.Entities.Enums.Advertisements;

namespace SportsInDAL.Data.Entities.Advertisements
{
    public class AdTargetAudience : BaseEntity
    {
        public Guid AdvertisementId { get; set; }
        public virtual Advertisement Advertisement { get; set; } = null!;
        public AudienceType Audience { get; set; }
    }
}
