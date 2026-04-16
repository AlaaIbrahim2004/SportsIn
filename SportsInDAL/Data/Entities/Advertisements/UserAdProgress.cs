namespace SportsInDAL.Data.Entities.Advertisements
{
    public class UserAdProgress : BaseEntity
    {
        public Guid AdvertisementId { get; set; }
        public virtual Advertisement Advertisement { get; set; } = null!;
        public double WatchedTime { get; set; } // الوقت الذي شاهده المستخدم بالثواني
        public bool IsWatched { get; set; } // هل أكمل المشاهدة للنهاية؟
        public DateTime LastWatchedAt { get; set; } // آخر مرة فتح فيها الإعلان
        public double VideoZoomScale { get; set; } = 1.0; // مقياس الزووم المفضل
    }
}
