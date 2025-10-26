using System.ComponentModel.DataAnnotations.Schema;

namespace SportsInDAL.Data.Entities
{
    public class CoachCertification
    {
        public int CoachId { get; set; }
        public int CertificationId { get; set; }

        [ForeignKey(nameof(CoachId))]
        public virtual Coach Coach { get; set; } = null!;

        [ForeignKey(nameof(CertificationId))]
        public virtual Certification Certification { get; set; } = null!;
    }
}