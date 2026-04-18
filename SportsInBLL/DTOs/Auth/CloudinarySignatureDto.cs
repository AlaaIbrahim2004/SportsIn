using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.DTOs.Auth
{
    public class CloudinarySignatureDto
    {
        public string Signature { get; set; } = null!;
        public long Timestamp { get; set; }
        public string ApiKey { get; set; } = null!;
        public string CloudName { get; set; } = null!;
    }
}
