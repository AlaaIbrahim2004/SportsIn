using Microsoft.AspNetCore.Identity;
using SportsInDAL.Data.Entities.Achievements;
using SportsInDAL.Data.Entities.Advertisements;
using SportsInDAL.Data.Entities.Chat;
using SportsInDAL.Data.Entities.chatbot;
using SportsInDAL.Data.Entities.Courses;
using SportsInDAL.Data.Entities.Enums;
using SportsInDAL.Data.Entities.Notifications;
using SportsInDAL.Data.Entities.Posts;
using SportsInDAL.Data.Entities.VideoAnalysis;

namespace SportsInDAL.Data.Entities
{
    public class AppUser : IdentityUser
    {
        public Name Name { get; set; } = null!;
        public Gender Gender { get; set; }
        public string Location { get; set; } = null!;
        public virtual Player? PlayerProfile { get; set; }
        public virtual Coach? CoachProfile { get; set; }
        public virtual Club? ClubProfile { get; set; }
        public virtual Scout? ScoutProfile { get; set; }
        public virtual Institute? InstituteProfile { get; set; }
        public string? ProfilePicture { get; set; }
        public bool IsAgree { get; set; }
        public string? Bio { get; set; }

        public bool IsVerified { get; set; } = false;

        public  bool IsBanned { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // New adds
        public string? PasswordResetCode { get; set; }
        public DateTime? ResetCodeExpiry { get; set; }

        // Posts
        public virtual ICollection<Post> Posts { get; set; } = new HashSet<Post>();
        public virtual ICollection<UserPostProgress> PostProgresses { get; set; } = new HashSet<UserPostProgress>();

        // Achievements
        public virtual ICollection<Achievement> Achievements { get; set; } = new HashSet<Achievement>();

        // Courses
        public virtual ICollection<Enrollment> EnrolledCourses { get; set; } = new HashSet<Enrollment>();
        public virtual ICollection<Course> CreatedCourses { get; set; } = new HashSet<Course>();

        //Chat
        // --- NEW: Presence Tracking Fields ---
        // This handles the "Online/Offline" green dot in Screen 1 & 2
        public bool IsOnline { get; set; } = false;
        public DateTime LastSeen { get; set; } = DateTime.UtcNow;

        // Navigation for messages to handle counts and history
        public virtual ICollection<Message> SentMessages { get; set; } = new List<Message>();
        public virtual ICollection<Message> ReceivedMessages { get; set; } = new List<Message>();
        #region Chatbot Relation
        public virtual ICollection<ChatSession> AiChatSessions { get; set; } = new HashSet<ChatSession>();

        #endregion

        #region Video Analysis

        public ICollection<PlayerDrillAnalysis> PlayerAnalyses { get; set; } = new List<PlayerDrillAnalysis>();

        public ICollection<DrillAnalysis> GoalkeeperAnalyses { get; set; } = new List<DrillAnalysis>();
        public ICollection<DribblingDrillAnalysis> DribblingDrillAnalyses { get; set; } = new List<DribblingDrillAnalysis>();

        public ICollection<MatchAnalysis> MatchAnalyses { get; set; } = new List<MatchAnalysis>();
        #endregion


        // Advertisements
        public virtual ICollection<Advertisement> Advertisements { get; set; } = new HashSet<Advertisement>();
        public virtual ICollection<UserAdProgress> AdProgresses { get; set; } = new HashSet<UserAdProgress>();

        // --- FCM Push Notifications ---
        public virtual ICollection<UserDeviceToken> DeviceTokens { get; set; } = new HashSet<UserDeviceToken>();
    }
}
