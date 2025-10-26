using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SportsInDAL.Data.Entities
{
  
    public class SportTypeEntity
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)] 
        public int Id { get; set; } 

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = null!; 
        public virtual ICollection<ClubSportType> ClubSportTypes { get; set; } = new HashSet<ClubSportType>();
    }
}