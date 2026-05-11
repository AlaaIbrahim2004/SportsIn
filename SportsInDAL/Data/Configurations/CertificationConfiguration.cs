using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsInDAL.Data.Entities;

namespace SportsInDAL.Data.Configurations
{
    public class CertificationConfiguration : IEntityTypeConfiguration<Certification>
    {
        public void Configure(EntityTypeBuilder<Certification> builder)
        {
            builder.HasIndex(c => c.Name).IsUnique();
            builder.HasData(
               new Certification { Id = 1, Name = "CAF Pro" },
               new Certification { Id = 2, Name = "CAF A" },
               new Certification { Id = 3, Name = "CAF B" },
               new Certification { Id = 4, Name = "CAF C" },
               new Certification { Id = 5, Name = "UEFA Pro" },
               new Certification { Id = 6, Name = "UEFA A" },
               new Certification { Id = 7, Name = "UEFA B" },
               new Certification { Id = 8, Name = "FIFA Diploma" },
               new Certification { Id = 9, Name = "Fitness Coach Certification" },
               new Certification { Id = 10, Name = "Goalkeeper Coach Certification" },
               new Certification { Id = 11, Name = "Sports Nutritionist" },
               new Certification { Id = 12, Name = "First Aid / CPR" }
               );
        }
    }
}