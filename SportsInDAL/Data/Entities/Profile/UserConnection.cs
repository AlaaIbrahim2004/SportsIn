using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInDAL.Data.Entities.Profile
{
    public class UserConnection
    {
        // The user who sent the connection request
        public string SenderId { get; set; } = null!;
        public virtual AppUser Sender { get; set; } = null!;

        // The user receiving the connection request
        public string ReceiverId { get; set; } = null!;
        public virtual AppUser Receiver { get; set; } = null!;
        // Status of the connection: "Pending", "Accepted", "Rejected"
        public string Status { get; set; } = "Pending";

        public DateTime ActionDate { get; set; } = DateTime.UtcNow;
    }
}
