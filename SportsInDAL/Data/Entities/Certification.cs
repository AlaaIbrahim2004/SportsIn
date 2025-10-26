using System.ComponentModel.DataAnnotations; 

namespace SportsInDAL.Data.Entities
{
    public class Certification
    {
        public int Id { get; set; } 

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = null!; 
        public virtual ICollection<CoachCertification> CoachCertifications { get; set; } = new HashSet<CoachCertification>();
    }
}