using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInDAL.Data.Entities.Notifications
{
    public class UserDeviceToken : BaseEntity
    {
        public string Token { get; set; } = null!; // (Flutter/Swift)
        public string DeviceType { get; set; } = null!; // "Android", "iOS", "Web"
    }
}
