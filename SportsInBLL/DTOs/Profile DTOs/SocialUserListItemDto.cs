using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.DTOs.Profile_DTOs
{
    /// <summary>
    /// Lightweight DTO for listing users in Followers/Following/Connections lists.
    /// Includes essential info and relationship status for action buttons.
    /// </summary>
    public class SocialUserListItemDto
    {
        public string UserId { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string? ProfilePictureUrl { get; set; }
        public string UserType { get; set; } = null!;
        public string? Bio { get; set; }

        // Relationship flags for list action buttons
        public bool IsFollowedByMe { get; set; }

        // Tells the mobile app what to render: "Accepted", "Pending_Sent", "Pending_Received", or null
        public string? ConnectionStatus { get; set; }
    }
}
