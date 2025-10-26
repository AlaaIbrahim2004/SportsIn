using System.ComponentModel.DataAnnotations.Schema;

namespace SportsInDAL.Data.Entities
{
    public class ClubSportType
    {
        public int ClubId { get; set; }
        public int SportTypeId { get; set; }

        [ForeignKey(nameof(ClubId))]
        public virtual Club Club { get; set; } = null!;

        [ForeignKey(nameof(SportTypeId))]
        public virtual SportTypeEntity SportType { get; set; } = null!;
    }
}