using Microsoft.EntityFrameworkCore;

namespace SportsInDAL.Data.Entities
{
    [Owned]
    public class Name
    {
        public string FirstName { get; set; } = null!;
        public string SecondName { get; set; } = null!;
    }
}
