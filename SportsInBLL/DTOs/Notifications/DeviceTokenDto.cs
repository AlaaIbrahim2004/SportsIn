using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.DTOs.Notifications
{
    public class DeviceTokenDto
    {
        [Required]
        public string Token { get; set; } = null!; 
        public string DeviceType { get; set; } = "Unknown"; // اختياري (Android, iOS, Web) عشان لو حبيت تفلتر بعدين
    }
}
