using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.DTOs.Profile_DTOs
{
    public class UserConnectionDto
    {
        public string Id { get; set; }=null!;
        public string FullName { get; set; }=null!;
        public string? ProfilePictureUrl { get; set; }

    }
}
