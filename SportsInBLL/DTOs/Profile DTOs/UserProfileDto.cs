using Microsoft.AspNetCore.Http;
using SportsInDAL.Data.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsInBLL.DTOs.Profile_DTOs
{
    public class UserProfileDto
    {

        // --- 1. Core Identity Data (Common for ALL) ---
        public string UserId { get; set; } = null!;
        [Required(ErrorMessage = "Full Name is required.")]
        [StringLength(100, MinimumLength = 3)]
        public string FullName { get; set; } = null!;
        public string UserType { get; set; } = null!; // "Player", "Coach", "Club", "Scout", "Institute"
       // public string Location { get; set; } = null!;
        public string? ProfilePictureUrl { get; set; }

        // Added to receive the actual image file from the mobile app
        public IFormFile? ProfileImage { get; set; }
        public string? Bio { get; set; }

        // --- 2. Sports Handling (Multiple for Clubs/Institutes, Single for Players/Coaches) ---
        // We use a List because a Club can have "Football, Basketball, etc."
        public List<int> Sports { get; set; } = new List<int>();

        // --- 3. Social Stats (Counters from Figma) ---
        public string FollowersCount { get; set; } = "0";
        public string FollowingCount { get; set; } = "0";
        public string ConnectionsCount { get; set; } = "0";
        public string AnalyzedPeopleCount { get; set; } = "0";

        // --- 4. Role-Specific Data (Flattened & Nullable) ---

        // Player Related
        [Range(50, 250, ErrorMessage = "Height must be between 50 and 250 cm.")]
        public double? Height { get; set; }
        [Range(20, 200, ErrorMessage = "Weight must be between 20 and 200 kg.")]
        public double? Weight { get; set; }
        public string? Position { get; set; }
        [Range(5, 99)]
        public int? Age { get; set; }
        public Gender Gender { get; set; }

        // Coach / Scout Related
        public int? YearsOfExperience { get; set; }
        public string? Specialization { get; set; }

        // Club Related
        public DateOnly? FoundationDate { get; set; }

        // Institute Related
        public string? Industry { get; set; }

        // --- 5. UI & Interaction Logic Flags ---
        public bool IsOwner { get; set; }
        public bool IsFollowedByMe { get; set; }
        public string? ConnectionStatus { get; set; } // Tells the mobile app what to render: "Accepted", "Pending_Sent", "Pending_Received", or null
    }
}
