using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities;
using SportsInDAL.Data.Entities.Enums;


namespace SportsInDAL.Data.Configurations
{
    public class SportTypeEntityConfiguration : IEntityTypeConfiguration<SportTypeEntity>
    {
        public void Configure(EntityTypeBuilder<SportTypeEntity> builder)
        {
            builder.HasData(
                Enum.GetValues(typeof(SportType))
                    .Cast<SportType>()
                    .Select(e => new SportTypeEntity { Id = (int)e, Name = e.ToString() })
            );
        }
    }
}