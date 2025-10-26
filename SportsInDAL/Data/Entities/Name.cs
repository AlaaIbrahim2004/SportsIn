using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInDAL.Data.Entities
{
    [Owned]
    public class Name
    {
        public string FirstName { get; set; } = null!;
        public string SecondName { get; set; } = null!;

    }
}
